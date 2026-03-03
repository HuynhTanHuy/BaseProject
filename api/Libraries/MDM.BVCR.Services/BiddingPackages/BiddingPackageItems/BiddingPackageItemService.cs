//using AutoMapper;
//using AutoMapper.QueryableExtensions;
//using MDM.BVCR.Core.Interfaces;
//using MDM.BVCR.Core.Models.BiddingPackages;
//using MDM.BVCR.Core.Models.Equipments;
//using MDM.BVCR.Core.Models.Identity;
//using MDM.BVCR.Core.Models.Suppliers;
//using MDM.BVCR.Domain.PostViewModels.BiddingPackages;
//using MDM.BVCR.Domain.ViewModels.BiddingPackages;
//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace MDM.BVCR.Services.BiddingPackages.BiddingPackageItems
//{
//    public class BiddingPackageItemService : MDMBaseService, IBiddingPackageItemService
//    {
//        //private readonly IRepository<BiddingPackageItem> _repository;
//        private readonly IRepository<Equipment> _equipmentRepository;
//        private readonly Guid _currentUserId;
//        private readonly IRepository<BiddingPackage> _biddingPackageRepository;
//        private readonly IRepository<EquipmentGroup> _equipmentGroupRepository;
//        public BiddingPackageItemService(
//            IHttpContextAccessor httpContextAccessor,
//            //IRepository<BiddingPackageItem> repository,
//            IRepository<BiddingPackage> biddingPackageRepository,
//             IRepository<Equipment> equipmentRepository,
//             IRepository<EquipmentGroup> equipmentGroupRepository,
//            IRepository<ApplicationUser> userRepository,
//            IMapper mapper) : base(httpContextAccessor, userRepository, mapper)
//        {
//            _equipmentRepository = equipmentRepository;
//            _biddingPackageRepository = biddingPackageRepository;
//            _currentUserId = GetCurrentUserId();
//            //_repository = repository;
//            _equipmentGroupRepository = equipmentGroupRepository;
//        }

//        public async Task<IQueryable<BiddingPackageItemViewModel>> GetAll()
//        {
//            var biddingPackageItems = await Task.Run(() => _repository.Queryable()
//             .Include(x => x.Creator).Include(x => x.Updator)
//            .Include(x => x.BiddingPackage)
//            .Include(x => x.EquipmentGroup)
//            .Include(x => x.Equipments)
//            .Where(x => !x.Delete));

//            return biddingPackageItems.ProjectTo<BiddingPackageItemViewModel>(_mapper.ConfigurationProvider);
//        }

//        public async Task<BiddingPackageItem> Add(PostBiddingPackageItemViewModel model)
//        {
//            var biddingPackage = await _biddingPackageRepository.FindAsync(model.BiddingPackageId);
//            if (biddingPackage is not { Delete: false }) throw new Exception($"Không tìm thấy BiddingPackageId {model.BiddingPackageId} trong hệ thống!");

//            var equipmentGroup = await _equipmentGroupRepository.FindAsync(model.EquipmentGroupId);
//            if (equipmentGroup is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentGroupId {model.EquipmentGroupId} trong hệ thống!");

//            var newData = _mapper.Map<PostBiddingPackageItemViewModel, BiddingPackageItem>(model);
//            newData.CreatorId = _currentUserId;
//            await _repository.AddAsync(newData);
//            await _repository.SaveNowAsync();
//            return newData;
//        }

//        public async Task<bool> Update(Guid id, PostBiddingPackageItemViewModel model)
//        {
//            var biddingPackage = await _biddingPackageRepository.FindAsync(model.BiddingPackageId);
//            if (biddingPackage is not { Delete: false }) throw new Exception($"Không tìm thấy BiddingPackageId {model.BiddingPackageId} trong hệ thống!");

//            var equipmentGroup = await _equipmentGroupRepository.FindAsync(model.EquipmentGroupId);
//            if (equipmentGroup is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentGroupId {model.EquipmentGroupId} trong hệ thống!");

//            var biddingPackageItem = await _repository.FindAsync(id);
//            if (biddingPackageItem is not { Delete: false }) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");
//            biddingPackageItem = _mapper.Map(model, biddingPackageItem);

//            biddingPackageItem.UpdateDate = DateTime.Now;
//            biddingPackageItem.UpdatorId = _currentUserId;
//            await _repository.UpdateAsync(biddingPackageItem);
//            await _repository.SaveNowAsync();
//            return true;
//        }

//        public async Task<bool> Delete(Guid id)
//        {
//            if (_equipmentRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.BiddingPackageItemId == id))
//            {
//                throw new Exception("Danh mục thầu đã được sử dụng. Không thể xóa!");
//            }

//            var biddingPackageItem = await _repository.FindAsync(id);
//            if (biddingPackageItem == null) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");
//            biddingPackageItem.Delete = true;
//            biddingPackageItem.UpdateDate = DateTime.Now;
//            biddingPackageItem.DeletorId = _currentUserId;
//            await _repository.UpdateAsync(biddingPackageItem);
//            await _repository.SaveNowAsync();
//            return true;
//        }
//    }
//}
