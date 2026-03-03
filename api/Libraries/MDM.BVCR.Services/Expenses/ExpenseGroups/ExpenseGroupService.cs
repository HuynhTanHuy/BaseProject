using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Expenses;
using MDM.BVCR.Domain.PostViewModels.Expenses;
using MDM.BVCR.Domain.ViewModels.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Expenses.ExpenseGroups
{
    public class ExpenseGroupService(
    IRepository<ExpenseGroup> repository,
    IMapper mapper )
    : IExpenseGroupService
    {
        public async Task<IQueryable<ExpenseGroupViewModel>> GetAll()
        {
            var expenseGroups = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

            return expenseGroups.ProjectTo<ExpenseGroupViewModel>(mapper.ConfigurationProvider);
        }

        public async Task<ExpenseGroup> Add(PostExpenseGroupViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã nhóm chi phí {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên nhóm chi phí {model.Name} đã tồn tại trong hệ thống!");
            }

            var newData = mapper.Map<PostExpenseGroupViewModel, ExpenseGroup>(model);

            await repository.AddAsync(newData);
            await repository.SaveNowAsync();
            return newData;
        }

        public async Task<bool> Update(Guid id, PostExpenseGroupViewModel model)
        {
            var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã nhóm chi phí {model.Code} đã tồn tại trong hệ thống!");
            }

            var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
            if (existName)
            {
                throw new Exception($"Tên nhóm chi phí {model.Name} đã tồn tại trong hệ thống!");
            }

            var expenseGroup = await repository.FindAsync(id);
            if (expenseGroup is not { Delete: false }) return false;
            expenseGroup = mapper.Map(model, expenseGroup);

            expenseGroup.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(expenseGroup);
            await repository.SaveNowAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            //if (equipmentRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.ExpenseGroupId == id))
            //{
            //    throw new Exception("nhóm chi phí đã được sử dụng!");
            //}

            var expenseGroup = await repository.FindAsync(id);
            if (expenseGroup == null) return false;
            expenseGroup.Delete = true;
            expenseGroup.UpdateDate = DateTime.Now;
            await repository.UpdateAsync(expenseGroup);
            await repository.SaveNowAsync();
            return true;
        }
    }
}
