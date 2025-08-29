using Al_Furat.Server.Dtos.BlogPosts;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IBlogPostService : IGenericService<BlogPost, BlogPostDto, UpdateBlogPostDto, CreateBlogPostDto>;