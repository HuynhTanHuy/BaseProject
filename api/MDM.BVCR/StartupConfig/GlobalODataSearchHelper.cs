using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace MDM.BVCR.StartupConfig
{
    public static class GlobalODataSearchHelper
    {
        public static IQueryable<T> ApplyGlobalSearch<T>(this IQueryable<T> source, string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return source;

            keyword = keyword.ToLower();
            var param = Expression.Parameter(typeof(T), "x");

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(string));

            Expression? predicate = null;

            foreach (var prop in props)
            {
                var propertyAccess = Expression.Property(param, prop);

                // Kiểm tra null trước khi gọi ToLower().Contains()
                var notNull = Expression.NotEqual(propertyAccess, Expression.Constant(null, typeof(string)));

                var toLowerCall = Expression.Call(
                    propertyAccess,
                    typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!
                );

                var containsCall = Expression.Call(
                    toLowerCall,
                    typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!,
                    Expression.Constant(keyword)
                );

                var safeContains = Expression.AndAlso(notNull, containsCall);
                predicate = predicate == null ? safeContains : Expression.OrElse(predicate, safeContains);
            }

            if (predicate == null)
                return source;

            var lambda = Expression.Lambda<Func<T, bool>>(predicate, param);
            return source.Where(lambda);
        }
    }

    public class GlobalODataSearchFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context) { }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var searchKeyword = context.HttpContext.Request.Query["$search"].ToString();
            if (string.IsNullOrWhiteSpace(searchKeyword))
                return;

            if (context.Result is ObjectResult result && result.Value is IQueryable query)
            {
                var elementType = query.ElementType;

                // Gọi hàm ApplyGlobalSearch<T> qua reflection
                var method = typeof(GlobalODataSearchHelper)
                    .GetMethod(nameof(GlobalODataSearchHelper.ApplyGlobalSearch))!
                    .MakeGenericMethod(elementType);

                var filteredQuery = method.Invoke(null, new object[] { query, searchKeyword });
                result.Value = filteredQuery;
            }
        }
    }
}
