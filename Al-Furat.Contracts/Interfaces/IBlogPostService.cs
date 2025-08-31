using Al_Furat.Contracts.Dtos.BlogPosts;

namespace Al_Furat.Contracts.Interfaces;

public interface IBlogPostService : IGenericService<BlogPostDto, UpdateBlogPostDto, CreateBlogPostDto>;