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
    public interface IExpenseGroupService
    {
        public Task<IQueryable<ExpenseGroupViewModel>> GetAll();
        public Task<ExpenseGroup> Add(PostExpenseGroupViewModel model);
        public Task<bool> Update(Guid id, PostExpenseGroupViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
