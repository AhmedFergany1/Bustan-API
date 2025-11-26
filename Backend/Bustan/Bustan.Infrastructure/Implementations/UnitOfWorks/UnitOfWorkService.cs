using AutoMapper;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Infrastructure.Implementations.Services;


namespace Bustan.Infrastructure.Implementations.UnitOfWorks
{
    public class UnitOfWorkService : IUnitOfWorkService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        public UnitOfWorkService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        private IProductService productService;
        public IProductService ProductService
        {
            get
            {
                return productService ??= new ProductService(_unit, _mapper);
            }
        }
        //    private IProductImageService productImageService;
        //    public IProductImageService ProductImageService
        //    {
        //        get
        //        {
        //            return productImageService ??= new ProductImageService(_context);
        //        }
        //    }
        private ICategoryService categoryService;
        public ICategoryService CategoryService
        {
            get
            {
                return categoryService ??= new CategoryService(_unit, _mapper);
            }
        }
        //    private IAppUserService appUserService;
        //    public IAppUserService AppUserService
        //    {
        //        get
        //        {
        //            return appUserService ??= new AppUserService(_context);
        //        }
        //    }
        //    private IOfferService offerService;
        //    public IOfferService OfferService
        //    {
        //        get
        //        {
        //            return offerService ??= new OfferService(_context);
        //        }
        //    }
        //    private IOfferProductService offerProductService;
        //    public IOfferProductService OfferProductService
        //    {
        //        get
        //        {
        //            return offerProductService ??= new OfferProductService(_context);
        //        }
        //    }
        //    private IOrderService orderService;
        //    public IOrderService OrderService
        //    {
        //        get
        //        {
        //            return orderService ??= new OrderService(_context);
        //        }
        //    }
        //    private IOrderItemService orderItemService;
        //    public IOrderItemService OrderItemService
        //    {
        //        get
        //        {
        //            return orderItemService ??= new OrderItemService(_context);
        //        }
        //    }
        private ISupplierService supplierService;
        public ISupplierService SupplierService
        {
            get
            {
                return supplierService ??= new SupplierService(_unit, _mapper);
            }
        }
        //    private IReviewService reviewService;
        //    public IReviewService ReviewService
        //    {
        //        get
        //        {
        //            return reviewService ??= new ReviewService(_context);
        //        }
        //    }
        //    private IWishlistService wishlistService;
        //    public IWishlistService WishlistService
        //    {
        //        get
        //        {
        //            return wishlistService ??= new WishlistService(_context);
        //        }
        //    }
        //    private IWishlistProductService wishlistProductService;
        //    public IWishlistProductService WishlistProductService
        //    {
        //        get
        //        {
        //            return wishlistProductService ??= new WishlistProductService(_context);
        //        }
        //    }
        //    private ICartService cartService;
        //    public ICartService CartService
        //    {
        //        get
        //        {
        //            return cartService ??= new CartService(_context);
        //        }
        //    }
        //    private ICartItemService cartItemService;
        //    public ICartItemService CartItemService
        //    {
        //        get
        //        {
        //            return cartItemService ??= new CartItemService(_context);
        //        }
        //    }

    }
}
