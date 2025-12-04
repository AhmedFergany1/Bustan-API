//using AutoMapper;
//using Bustan.Application.Interfaces.IServices;
//using Bustan.Application.Interfaces.IUnitOfWorks;
//using Bustan.Infrastructure.Implementations.Services;


//namespace Bustan.Infrastructure.Implementations.UnitOfWorks
//{
//    public class UnitOfWorkService : IUnitOfWorkService
//    {
//        private readonly IUnitOfWorkRepository _unit;
//        private readonly IMapper _mapper;
//        private readonly IFileService _fileService;
//        private readonly ICurrentUserService _currentUserService;

//        public UnitOfWorkService(
//            IUnitOfWorkRepository unit,
//            IMapper mapper,
//            IFileService fileService,
//            ICurrentUserService currentUserService)
//        {
//            _unit = unit;
//            _mapper = mapper;
//            _fileService = fileService;
//            _currentUserService = currentUserService;
//        }

//        private IProductService productService;
//        public IProductService ProductService
//        {
//            get
//            {
//                return productService ??= new ProductService(_unit, _mapper);
//            }
//        }
//        private IProductImageService productImageService;
//        public IProductImageService ProductImageService
//        {
//            get
//            {
//                return productImageService ??= new ProductImageService(_unit, _mapper, _fileService);
//            }
//        }
//        private ICategoryService categoryService;
//        public ICategoryService CategoryService
//        {
//            get
//            {
//                return categoryService ??= new CategoryService(_unit, _mapper, _fileService);
//            }
//        }
//        private IAppUserService appUserService;
//        public IAppUserService AppUserService
//        {
//            get
//            {
//                return appUserService ??= new AppUserService(_unit, _mapper);
//            }
//        }
//        private IOfferService offerService;
//        public IOfferService OfferService
//        {
//            get
//            {
//                return offerService ??= new OfferService(_unit, _mapper);
//            }
//        }
//        private IOfferProductService offerProductService;
//        public IOfferProductService OfferProductService
//        {
//            get
//            {
//                return offerProductService ??= new OfferProductService(_unit, _mapper);
//            }
//        }
//        private IOrderService orderService;
//        public IOrderService OrderService
//        {
//            get
//            {
//                return orderService ??= new OrderService(_unit, _mapper, ProductService, _currentUserService, _fileService);
//            }
//        }
//        //    private IOrderItemService orderItemService;
//        //    public IOrderItemService OrderItemService
//        //    {
//        //        get
//        //        {
//        //            return orderItemService ??= new OrderItemService(_context);
//        //        }
//        //    }
//        private ISupplierService supplierService;
//        public ISupplierService SupplierService
//        {
//            get
//            {
//                return supplierService ??= new SupplierService(_unit, _mapper);
//            }
//        }
//        //    private IReviewService reviewService;
//        //    public IReviewService ReviewService
//        //    {
//        //        get
//        //        {
//        //            return reviewService ??= new ReviewService(_context);
//        //        }
//        //    }
//        private IWishListService wishListService;
//        public IWishListService WishListService
//        {
//            get
//            {
//                return wishListService ??= new WishListService(_unit, _mapper, ProductService);
//            }
//        }
//        private IWishListProductService wishListProductService;
//        public IWishListProductService WishListProductService
//        {
//            get
//            {
//                return wishListProductService ??= new WishListProductService(_unit, _mapper);
//            }
//        }
//        private ICartService cartService;
//        public ICartService CartService
//        {
//            get
//            {
//                return cartService ??= new CartService(_unit, _mapper);
//            }
//        }
//        private ICartItemService cartItemService;
//        public ICartItemService CartItemService
//        {
//            get
//            {
//                return cartItemService ??= new CartItemService(_unit, _mapper, ProductService);
//            }
//        }
//    }
//}
