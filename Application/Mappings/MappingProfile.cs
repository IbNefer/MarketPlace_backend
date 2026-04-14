using Application.DTOs.Request.Account;
using Application.DTOs.Request.Categories;
using Application.DTOs.Request.Contributors;
using Application.DTOs.Request.Ressources;
using Application.DTOs.Request.Reviews;
using Application.DTOs.Request.Roles;
using Application.DTOs.Request.Subcategories;
using Application.DTOs.Request.Tags;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Category;
using Application.DTOs.Response.Contributors;
using Application.DTOs.Response.Ressource;
using Application.DTOs.Response.Reviews;
using Application.DTOs.Response.Roles;
using Application.DTOs.Response.Subcategory;
using Application.DTOs.Response.Tag;
using Application.DTOs.Response.TradeItems;
using Application.DTOs.Response.Trades;
using Application.DTOs.Response.Transaction;
using Application.DTOs.Response.Trees;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;
using AutoMapper;
using Domain.Entity;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ==========================================
            // 1. CATEGORY & SUBCATEGORY
            // ==========================================
            CreateMap<CategoryCreateRequest, Category>();
            CreateMap<CategoryUpdateRequest, Category>();
            CreateMap<Category, CategoryResponse>();
            CreateMap<Category, CategoryDetailResponse>();

            CreateMap<SubcategoryCreateRequest, Subcategory>();
            CreateMap<SubcategoryUpdateRequest, Subcategory>();
            CreateMap<Subcategory, SubcategoryResponse>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.category.Name));

            // ==========================================
            // 2. CONTRIBUTOR & USER
            // ==========================================
            CreateMap<ContributorCreateRequest, Contributor>();
            CreateMap<ContributorUpdateRequest, Contributor>();
            CreateMap<Contributor, ContributorResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.user.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.user.Email))
                .ForMember(dest => dest.JoinedAt, opt => opt.MapFrom(src => src.user.CreatedAt))
                .ForMember(dest => dest.TotalPoints, opt => opt.MapFrom(src => src.TotalPoint));

            // ==========================================
            // 3. RESSOURCE & TAGS
            // ==========================================
            CreateMap<RessourceCreateRequest, Ressource>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Tags, opt => opt.Ignore());

            CreateMap<Ressource, RessourceResponseDTO>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Name))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.subject.Name))
                .ForMember(dest => dest.ContributorName, opt => opt.MapFrom(src => src.Contributor.user.Name))
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags.Select(t => t.Name)));

            CreateMap<TagCreateRequest, Tag>();
            CreateMap<Tag, TagResponse>()
                .ForMember(dest => dest.ResourcesCount, opt => opt.MapFrom(src => src.Resources.Count));

            // ==========================================
            // 4. REVIEWS
            // ==========================================
            CreateMap<ReviewCreateRequest, Review>();
            CreateMap<Review, ReviewResponse>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.user.Name))
                .ForMember(dest => dest.UserAvatarUrl, opt => opt.MapFrom(src => src.user.Contributor.AvatarUrl));

            // ==========================================
            // 5. ROLES
            // ==========================================
            CreateMap<RoleCreateRequest, Role>();
            CreateMap<Role, RoleResponse>();

            // ==========================================
            // 6. TRADES (INTERCAMBIOS)
            // ==========================================
            CreateMap<Trade, TradeResponse>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender.Name))
                .ForMember(dest => dest.ReceiverName, opt => opt.MapFrom(src => src.Receiver.Name));

            CreateMap<TradeItem, TradeItemResponse>()
                .ForMember(dest => dest.RessourceTitle, opt => opt.MapFrom(src => src.ressource.Title))
                .ForMember(dest => dest.RessourceThumbnail, opt => opt.MapFrom(src => src.ressource.ThumbnailUrl));

            // ==========================================
            // 7. USER & ACCOUNT
            // ==========================================
            CreateMap<CreateUserDTO, User>();
            CreateMap<UpdateUserDTO, User>();

            CreateMap<User, UserResponseDTO>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.role.Name))
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Wallet != null ? src.Wallet.Balance : 0));

            // ==========================================
            // 8. WALLET & TRANSACTIONS (Configuración Unificada)
            // ==========================================
            CreateMap<Wallet, WalletResponse>()
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.Balance))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.user.Name))
                .ForMember(dest => dest.Transactions, opt => opt.MapFrom(src => src.user.Transactions));

            CreateMap<Transaction, TransactionResponse>()
                .ForMember(dest => dest.ResourceTitle, opt => opt.MapFrom(src =>
                    src.Ressource != null ? src.Ressource.Title : "Movimiento Administrativo (Depósito/Retiro)"))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.PricePurchase))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.CreatedAt));

            // ==========================================
            // 9. TREES (Árboles de selección)
            // ==========================================
            CreateMap<Category, CategoryTreeDTO>();
            CreateMap<Subcategory, SubcategoryTreeDTO>();
            CreateMap<Subject, SubjectTreeDTO>();
        }
    }
};
