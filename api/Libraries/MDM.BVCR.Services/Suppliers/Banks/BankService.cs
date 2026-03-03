using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Models.Suppliers.ViewModels;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Workbooks.NET;

namespace MDM.BVCR.Services.Suppliers.Banks
{
    public class BankService : IBankService
    {
        private readonly IRepository<Bank> _bankRepository;
        private readonly IMapper _mapper;
        public BankService(IRepository<Bank> bankRepository, IMapper mapper)
        {
            _bankRepository = bankRepository;
            _mapper = mapper;
        }


        public async Task<List<BankViewModel>> GetAll()
        {
            return await _bankRepository.QueryableAsNoTracking()
                .Where(x => !x.Delete)
                .ProjectTo<BankViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
    }
}
