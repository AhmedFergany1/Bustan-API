namespace Bustan.Application.Resources
{
    public static class SharedResourceKeys
    {
        // Exceptions
        public const string InsufficientStock = "InsufficientStock";
        public const string PriceChanged = "PriceChanged";

        public const string NotFoundExWithKey = "NotFoundExWithKey";
        public const string NotFoundEx = "NotFoundEx";
        public const string ValidationFailed = "ValidationFailed";

        public const string User = "User";
        public const string CartOfUser = "CartOfUser";
        public const string Product = "Product";
        public const string CartItem = "CartItem";
        public const string Category = "Category";
        public const string Offer = "Offer";
        public const string OfferProduct = "OfferProduct";
        public const string Order = "Order";
        public const string OrderItem = "OrderItem";
        public const string Supplier = "Supplier";
        public const string WishlistOfUser = "WishlistOfUser";
        public const string WishlistProduct = "WishlistProduct";
        public const string ProductExistInCart = "ProductExistInCart";
        public const string SomeProductsDoNotExist = "SomeProductsDoNotExist";
        public const string OnlyProductAssignManual = "OnlyProductAssignManual";
        public const string AllProductsAssignedAlready = "AllProductsAssignedAlready";
        public const string ProductCannotRemoveFromOffer = "ProductCannotRemoveFromOffer";
        public const string NotAllowedToChangeOrderStatus = "NotAllowedToChangeOrderStatus";
        public const string ProductNotOwnedImage = "ProductNotOwnedImage";
        public const string ProductMustHaveAPrime = "ProductMustHaveAPrime";
        public const string ParentHasChildrenDB = "ParentHasChildrenDB";
        public const string OfferStatusUnauthorized = "OfferStatusUnauthorized";

        public const string RagCollection = "RagCollection";
        public const string RagCollectionFile = "RagCollectionFile";


        // AI
        public const string AISecurityViolation = "AISecurityViolation";
        public const string AI_Service_Error_Failure = "AI_Service_Error_Failure";
        public const string AI_Generation_Failed = "AI_Generation_Failed";
        public const string AI_Response_Empty = "AI_Response_Empty";


        // RAG
        public const string FileInvalidExtension = "FileInvalidExtension";
        public const string FileMaxSizeExceeded = "FileMaxSizeExceeded";
        public const string FileInvalidEncoding = "FileInvalidEncoding";
        public const string CollectionNameRequired = "CollectionNameRequired";
        public const string CollectionLength = "CollectionLength";
        public const string CollectionNameAllowedChars = "CollectionNameAllowedChars";
        public const string CollectionNameNoSpaces = "CollectionNameNoSpaces";
        public const string CollectionNameReserved = "CollectionNameReserved";
        public const string InternalServerError = "InternalServerError";
        public const string IndexedSuccessfully = "IndexedSuccessfully";
        public const string CollectionIDNotFound = "CollectionIDNotFound";
        public const string FileNameAlreadyExists = "FileNameAlreadyExists";
        //public const string CollectionNotFound = "CollectionNotFound";


        // Reviews
        public const string DataDeletedSuccessfully = "DataDeletedSuccessfully";
        public const string DataUpdatedSuccessfully = "DataUpdatedSuccessfully";
        public const string DataHiddenSuccessfully = "DataHiddenSuccessfully";
        public const string Review = "Review";
        public const string Rating = "Rating";
        public const string RatingInvalid = "RatingInvalid";
        public const string CommentInvalid = "CommentInvalid";
        public const string ReviewAlreadyApproved = "ReviewAlreadyApproved ";
        public const string ReviewRejectedCannotBeApproved = "ReviewRejectedCannotBeApproved ";
        public const string ReviewHiddenCannotBeRejected = "ReviewHiddenCannotBeRejected ";
        public const string ReviewAlreadyRejected = "ReviewAlreadyRejected ";
        public const string ReviewInvalidState = "ReviewInvalidState ";
        public const string ReviewAlreadyHidden = "ReviewAlreadyHidden";
        public const string ReviewRejectedCannotBeHidden = "ReviewRejectedCannotBeHidden";
        public const string ReviewRejectedCannotBeEdited = "ReviewRejectedCannotBeEdited";
        public const string DeliveryOrderReviewInvalid = "DeliveryOrderReviewInvalid";
        public const string NoCollectionWithThisName = "NoCollectionWithThisName";


        //Custom
        public const string UserNotFound = "UserNotFound";
        public const string UserUpdated = "UserUpdated";
        public const string UserDeleted = "UserDeleted";
        public const string UserBlocked = "UserBlocked";
        public const string UserUnBlocked = "UserUnBlocked";
        public const string UserRetrieved = "UserRetrieved";
        public const string Image = "Image";
        public const string CategoryName = "CategoryName";
        public const string PhoneNumber = "PhoneNumber";
        public const string Address = "Address";
        public const string Message = "Message";
        public const string Name = "Name";
        public const string Title = "Title";
        public const string Discount = "Discount";
        public const string PageNumber = "PageNumber";
        public const string PageSize = "PageSize";
        public const string Question = "Question";
        public const string QuestionTooShort = "QuestionTooShort";
        public const string QuestionTooLong = "QuestionTooLong";
        public const string QuestionContainsForbiddenSql = "QuestionContainsForbiddenSql";


        // CartItem
        public const string CartItemAdded = "CartItemAdded";
        public const string CartItemDeleted = "CartItemDeleted";
        public const string CartItemUpdated = "CartItemUpdated";

        public const string CartItemExist = "CartItemExist";
        public const string CartItemNotExist = "CartItemNotExist";

        public const string CartCleared = "CartCleared";


        // Category
        public const string CategoryCreated = "CategoryCreated";
        public const string CategoryUpdated = "CategoryUpdated";
        public const string CategoryDeleted = "CategoryDeleted";


        // Contact Us
        public const string ContactSuccess = "ContactSuccess";
        public const string ContactFailed = "ContactFailed";


        // OfferProduct
        public const string ProductsAddedToOffer = "ProductsAddedToOffer";
        public const string ProductsDeletedfromOffer = "ProductsDeletedfromOffer";
        
        
        // Offer
        public const string OfferAdded = "OfferAdded";
        public const string OfferDeleted = "OfferDeleted";
        public const string OfferUpdated = "OfferUpdated";
        public const string OfferExpireUpdated = "OfferExpireUpdated";


        // Product Image
        public const string ProductImageAdded = "ProductImageAdded";
        public const string ProductImageDeleted = "ProductImageDeleted";
        public const string ImagePrimeUpdated = "ImagePrimeUpdated";

        public const string NoImageUploaded = "NoImageUploaded";


        public const string ImageValid = "ImageValid";



        // Product
        public const string ProductCreated = "ProductCreated";
        public const string ProductUpdated = "ProductUpdated";
        public const string ProductDeleted = "ProductDeleted";

        public const string ProductNotFound = "ProductNotFound";
        public const string FromDateToDate = "FromDateToDate";


        // Supplier
        public const string SupplierAdded = "SupplierAdded";
        public const string SupplierUpdated = "SupplierUpdated";
        public const string SupplierDeleted = "SupplierDeleted";

        public const string SupplierNotFound = "SupplierNotFound";


        // WishList
        public const string ProductAddedToWishList = "ProductAddedToWishList";
        public const string ProductDeletedFromWishList = "ProductDeletedFromWishList";
        
        public const string WishListCleared = "WishListCleared";


        public const string PhoneNumberInValid = "PhoneNumberInValid";
        public const string AddressInValid = "AddressInValid";
        public const string MessageInValid = "MessageInValid";


        // Order
        public const string OrderAddressInValid = "OrderAddressInValid";
        public const string OrderAddressRequired = "OrderAddressRequired";
        public const string PhoneNumberRequired = "PhoneNumberRequired";
        public const string DeliveryFee = "DeliveryFee";
        public const string OrderItemsRequired = "OrderItemsRequired";
        public const string OrderAdded = "OrderAdded";
        public const string OrderStatusUpdated = "OrderStatusUpdated";
        public const string InvalidOrderStatus = "InvalidOrderStatus";
        public const string DataRetrievedSuccessfully = "DataRetrievedSuccessfully";
        public const string InvoicePdfUploaded = "InvoicePdfUploaded";
        public const string File = "File";
        public const string FilePdfInvalid = "FilePdfInvalid";
        public const string FileLength = "FileLength";


        public const string OrderStatusChangedSubject = "OrderStatusChangedSubject ";
        public const string OrderStatusChangedBodyHtml = "OrderStatusChangedBodyHtml ";
        
        public const string DataCreatedSuccessfully = "DataCreatedSuccessfully ";



        // AddUser Validators
        public const string FNameRequired = "FNameRequired";
        public const string LNameRequired = "LNameRequired";
        public const string UserNameRequired = "UserNameRequired";
        public const string EmailRequired = "EmailRequired";
        public const string PasswordRequired = "PasswordRequired";
        public const string CityRequired = "CityRequired";
        public const string FNameInValid = "FNameInValid";
        public const string LNameInValid = "LNameInValid";
        public const string UserNameInValid = "UserNameInValid";
        public const string EmailInValid = "EmailInValid";
        public const string PasswordInValid = "PasswordInValid";
        public const string CityInValid = "CityInValid";
        public const string EmailAlreadyExists = "EmailAlreadyExists";
        public const string UserNameAlreadyExists = "UserNameAlreadyExists";
        public const string PasswordNotMatch = "PasswordNotMatch";
        public const string PasswordSpace = "PasswordSpace";
        public const string UserNameOrEmailRequired = "UserNameOrEmailRequired";
        
        public const string EmailNotFoundOrConfirmedReConfirmation = "EmailNotFoundOrConfirmedReConfirmation";
        public const string EmailSendFailedReConfirmation = "EmailSendFailedReConfirmation";
        
        public const string CodeRequired = "CodeRequired";
        public const string UserIdRequired = "UserIdRequired";

        public const string ProductIdNotFound = "ProductIdNotFound";
        public const string QuantityRequired = "QuantityRequired";
        public const string QuantityInValid = "QuantityInValid";

        public const string CategoryExist = "CategoryExist";

        public const string TitleLength = "TitleLength";
        public const string DescriptionLength = "DescriptionLength";
        public const string DescountLength = "DescountLength";
        public const string InValidOfferType = "InValidOfferType";


        public const string CategoryRequiredForCategoryOffer = "CategoryRequiredForCategoryOffer";
        public const string CategoryMustBeEmptyForGeneralOffer = "CategoryMustBeEmptyForGeneralOffer";
        public const string CategoryMustBeEmptyForOnlyProductOffer = "CategoryMustBeEmptyForOnlyProductOffer";

        public const string CategoryNotFound = "CategoryNotFound";

        public const string StartDateRequired = "StartDateRequired";
        public const string StartDateMustBeTodayOrFuture = "StartDateMustBeTodayOrFuture";

        public const string EndDateRequired = "EndDateRequired";
        public const string EndDateMustBeGreaterThanStart = "EndDateMustBeGreaterThanStart";
        public const string EndDateMustBeFuture = "EndDateMustBeFuture";



        // General
        public const string Required = "Required";
        public const string Empty = "Empty";
        public const string MustBePositive = "MustBePositive";
        public const string AlreadyExists = "AlreadyExists";
        public const string NotExist = "NotExist";
        public const string NotValid = "NotValid";


        // AddProduct specific
        public const string ProductName = "ProductName";
        public const string ShortDescription = "ShortDescription";
        public const string Description = "Description";
        public const string PurchasePrice = "PurchasePrice";
        public const string SellingPrice = "SellingPrice";
        public const string InStock = "InStock";
        public const string SoldQuantity = "SoldQuantity";
        public const string CategoryId = "CategoryId";
        public const string SupplierId = "SupplierId";

        // Supplier specific
        public const string SupplierNameExist = "SupplierNameExist";



        // General
        public const string Success = "Success";
        public const string Failed = "Failed";
        public const string InvalidRequest = "InvalidRequest";
        public const string NotFound = "NotFound";
        public const string Unauthorized = "Unauthorized";
        public const string Forbidden = "Forbidden";
        public const string ServerError = "ServerError";

        // Auth
        public const string SignInSuccess = "SignInSuccess";
        public const string RegistrationSuccess = "RegistrationSuccess";
        public const string RegistrationFailed = "RegistrationFailed";
        public const string PhoneAlreadyExists = "PhoneAlreadyExists";
        public const string InvalidCredentials = "InvalidCredentials";
        public const string AccountLocked = "AccountLocked";
        public const string EmailNotConfirmed = "EmailNotConfirmed";
        public const string EmailConfirmed = "EmailConfirmed";
        public const string EmailConfirmationFailed = "EmailConfirmationFailed";
        public const string PasswordChanged = "PasswordChanged";
        public const string PasswordChangeFailed = "PasswordChangeFailed";

        // Roles
        public const string RoleNotFound = "RoleNotFound";
        public const string RoleAssigned = "RoleAssigned";
        public const string RoleAssignmentFailed = "RoleAssignmentFailed";

        // CRUD
        public const string Created = "Created";
        public const string Updated = "Updated";
        public const string Deleted = "Deleted";
        public const string CreateFailed = "CreateFailed";
        public const string UpdateFailed = "UpdateFailed";
        public const string DeleteFailed = "DeleteFailed";

        // Validation
        public const string InvalidFormat = "InvalidFormat";
        public const string MinLength = "MinLength";
        public const string InvalidEmail = "InvalidEmail";
        public const string InvalidPhoneNumber = "InvalidPhoneNumber";

        // Pagination
        public const string PageOutOfRange = "PageOutOfRange";

        // Files
        public const string FileUploaded = "FileUploaded";
        public const string FileUploadFailed = "FileUploadFailed";
        public const string UnsupportedFileType = "UnsupportedFileType";
        public const string FileTooLarge = "FileTooLarge";

        // Email
        public const string EmailSent = "EmailSent";
        public const string EmailFailed = "EmailFailed";

        // System
        public const string OperationCompleted = "OperationCompleted";
        public const string OperationFailed = "OperationFailed";
    }

}
