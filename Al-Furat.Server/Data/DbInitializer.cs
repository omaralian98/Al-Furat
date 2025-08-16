using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Data;

public static class DbInitializer
{
    public static async Task SeedMembers(IServiceScope serviceScope)
    {
        await using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        string dirctoryPath = Path.Combine(env.WebRootPath, "images/founders-pictures/");

        string smirProfileImagePath = Path.Combine(dirctoryPath, "samir.jpg");
        await using FileStream smirStream = new(smirProfileImagePath, FileMode.Open, FileAccess.Read);     
        
        IFormFile smirProfileFormFile = new FormFile(smirStream, 0, smirStream.Length, null, Path.GetFileName(smirStream.Name))
        {
          Headers = new HeaderDictionary(),
          ContentType = "image/jpeg"
        };

        string saeedProfileImagePath = Path.Combine(dirctoryPath, "saeed.jpg");
        await using FileStream saeedStream = new(saeedProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile saeedProfileFormFile = new FormFile(saeedStream, 0, saeedStream.Length, null, Path.GetFileName(saeedStream.Name))
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        string suleimanProfileImagePath = Path.Combine(dirctoryPath, "suleiman.jpg");
        await using FileStream suleimanStream = new(suleimanProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile suleimanProfileFormFile = new FormFile(suleimanStream, 0, suleimanStream.Length, null, Path.GetFileName(suleimanStream.Name))
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        string salimProfileImagePath = Path.Combine(dirctoryPath, "salim.jpg");
        await using FileStream salimStream = new(salimProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile salimProfileFormFile = new FormFile(salimStream, 0, salimStream.Length, null, Path.GetFileName(salimStream.Name))
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        var smirProfileImage = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(smirProfileFormFile));
        var saeedProfileImage = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(saeedProfileFormFile));
        var suleimanProfileImage = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(suleimanProfileFormFile));
        var salimProfileImage = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(salimProfileFormFile));
        
        List<TeamMember> teamMembers =
        [
            new TeamMember()
            {
                Phone = "+963 933 457 088",
                ProfileImage = smirProfileImage,
                SocialLinks =
                [
                    new SocialLink()
                    {
                        Platform = Platform.Facebook,
                        Url = "https://www.facebook.com/profile.php?id=100002105857162"
                    },
                    new SocialLink()
                    {
                        Platform = Platform.WhatsApp,
                        Url = "https://wa.me/qr/2C6ERMFAUPJXK1"
                    }
                ],
                TeamMemberTranslations =
                [
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Name = "سمير العليان",
                        Role = "مؤسس",
                    },
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Name = "Samir Al-Alyan",
                        Role = "Founder",
                    }
                ]
            },
            new TeamMember()
            {
                ProfileImage = saeedProfileImage,
                SocialLinks =
                [
                    new SocialLink()
                    {
                        Platform = Platform.Facebook,
                        Url = "https://www.facebook.com/saeed.alian35"
                    }
                ],
                TeamMemberTranslations =
                [
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Name = "سعيد العليان",
                        Role = "مؤسس",
                    },
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Name = "Saeed Al-Alyan",
                        Role = "Founder",
                    }
                ]
            },
            new TeamMember()
            {
                ProfileImage = suleimanProfileImage,
                SocialLinks =
                [
                    new SocialLink()
                    {
                        Platform = Platform.Facebook,
                        Url = "https://www.facebook.com/profile.php?id=100010629821723"
                    }
                ],
                TeamMemberTranslations =
                [
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Name = "سليمان العليان",
                        Role = "مؤسس",
                    },
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Name = "Suleiman Al-Alyan",
                        Role = "Founder",
                    }
                ]
            },
            new TeamMember()
            {
                ProfileImage = salimProfileImage,
                SocialLinks =
                [
                    new SocialLink()
                    {
                        Platform = Platform.Facebook,
                        Url = "https://www.facebook.com/salim.alayan.3"
                    }
                ],
                TeamMemberTranslations =
                [
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Name = "سليم العليان",
                        Role = "مؤسس",
                    },
                    new TeamMemberTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Name = "Salim Al-Alyan",
                        Role = "Founder",
                    }
                ]
            }
        ];

        await context.TeamMembers.AddRangeAsync(teamMembers);
        await context.SaveChangesAsync();
    }

    public static async Task Initialize(IServiceScope serviceScope)
    {
        using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (context.TeamMembers.Any() == false)
        {
            await SeedMembers(serviceScope);
        }

        return;

        // // Seed Team Members
        // var teamMembers = new List<TeamMember>
        // {
        //     new TeamMember
        //     {
        //         Name = "John Doe",
        //         Role = "Lead Designer",
        //         Bio = "Experienced designer with 10+ years in the industry",
        //         Email = "john.doe@example.com",
        //         Phone = "+1234567890",
        //     },
        //     new TeamMember
        //     {
        //         Name = "Jane Smith",
        //         Role = "Creative Director",
        //         Bio = "Creative visionary with a passion for innovative design",
        //         Email = "jane.smith@example.com",
        //         Phone = "+1234567891",
        //     }
        // };
        //
        // await context.TeamMembers.AddRangeAsync(teamMembers);
        // await context.SaveChangesAsync();
        //
        // // Seed Work Projects
        // var workProjects = new List<WorkProject>
        // {
        //     new WorkProject
        //     {
        //         Title = "Modern Office Design",
        //         Description = "Contemporary office space design with focus on productivity and comfort",
        //         Technique = "3D Modeling",
        //         Materials = "Glass, Steel, Wood",
        //         CompletionDate = DateTime.UtcNow.AddMonths(-6),
        //         Client = "TechCorp Inc.",
        //         Location = "San Francisco, CA",
        //         Dimensions = "5000 sq ft",
        //         Duration = "3 months",
        //     },
        //     new WorkProject
        //     {
        //         Title = "Residential Villa",
        //         Description = "Luxury residential villa with modern amenities",
        //         Technique = "Architectural Design",
        //         Materials = "Concrete, Glass, Natural Stone",
        //         CompletionDate = DateTime.UtcNow.AddMonths(-3),
        //         Client = "Private Client",
        //         Location = "Beverly Hills, CA",
        //         Dimensions = "8000 sq ft",
        //         Duration = "8 months",
        //     }
        // };
        //
        // await context.WorkProjects.AddRangeAsync(workProjects);
        // await context.SaveChangesAsync();
        //
        // // Seed Blog Posts
        // var blogPosts = new List<BlogPost>
        // {
        //     new BlogPost
        //     {
        //         Title = "The Future of Design",
        //         Excerpt = "Exploring emerging trends in modern design",
        //         Content = "Design is constantly evolving...",
        //         Author = "John Doe",
        //         PublishDate = DateTime.UtcNow.AddDays(-30),
        //         ReadTimeInMinutes = 5
        //     },
        //     new BlogPost
        //     {
        //         Title = "Sustainable Architecture",
        //         Excerpt = "Building for a better future",
        //         Content = "Sustainability in architecture...",
        //         Author = "Jane Smith",
        //         PublishDate = DateTime.UtcNow.AddDays(-15),
        //         ReadTimeInMinutes = 7
        //     }
        // };
        //
        // await context.BlogPosts.AddRangeAsync(blogPosts);
        // await context.SaveChangesAsync();
        //
        //
        // // Seed Gallery Items
        // var galleryItems = new List<GalleryItem>
        // {
        //     new GalleryItem
        //     {
        //         Text = "Modern Living Room",
        //         ColumnsCount = 2,
        //         RowsCount = 1,
        //         DisplayOrder = 1
        //     },
        //     new GalleryItem
        //     {
        //         Text = "Kitchen Design",
        //         ColumnsCount = 1,
        //         RowsCount = 1,
        //         DisplayOrder = 2
        //     }
        // };
        //
        // await context.GalleryItems.AddRangeAsync(galleryItems);
        // await context.SaveChangesAsync();
        //
        // // Seed Localized Content (English and Arabic)
        // var localizedContents = new List<LocalizedContent>
        // {
        //     new LocalizedContent
        //     {
        //         LanguageCode = "en",
        //         Title = "Professional Team",
        //         Description = "Meet our experienced team of designers and architects",
        //         Content = "Our team consists of...",
        //         MetaTitle = "Our Team - Al Furat",
        //         MetaDescription = "Meet our professional team of designers and architects",
        //         MetaKeywords = "team, designers, architects, professionals"
        //     },
        //     new LocalizedContent
        //     {
        //         LanguageCode = "ar",
        //         Title = "فريق محترف",
        //         Description = "تعرف على فريقنا من المصممين والمهندسين المعماريين ذوي الخبرة",
        //         Content = "يتكون فريقنا من...",
        //         MetaTitle = "فريقنا - الفرات",
        //         MetaDescription = "تعرف على فريقنا المحترف من المصممين والمهندسين المعماريين",
        //         MetaKeywords = "فريق, مصممين, مهندسين معماريين, محترفين"
        //     }
        // };
        //
        // await context.LocalizedContents.AddRangeAsync(localizedContents);
        // await context.SaveChangesAsync();
    }
}

/*

     this.projects = [
     {
       id: 1,
       title: 'Damascus Palace Restoration',
       description: 'Complete restoration of traditional mosaic work in a historic Damascus palace, featuring geometric patterns and calligraphy.',
       category: 'mosaic',
       technique: 'Traditional Damascus Mosaic',
       materials: 'Marble, Mother-of-Pearl, Ebony Wood, Gold Leaf',
       completionDate: new Date('2024-10-15'),
       client: 'Syrian Ministry of Culture',
       location: 'Damascus, Syria',
       dimensions: '50m² total area',
       duration: '8 months',
       isFeatured: true,
       displayOrder: 1,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       galleryImages: [],
       localizedContents: []
     },
     {
       id: 2,
       title: 'Luxury Hotel Reception Desk',
       description: 'Stunning reception desk featuring intricate mother-of-pearl inlay work with traditional Syrian patterns.',
       category: 'inlay',
       technique: 'Mother-of-Pearl Inlay',
       materials: 'Walnut Wood, Mother-of-Pearl, Silver Wire',
       completionDate: new Date('2024-09-20'),
       client: 'Four Seasons Hotel',
       location: 'Beirut, Lebanon',
       dimensions: '4m x 2m x 1.2m',
       duration: '3 months',
       isFeatured: true,
       displayOrder: 2,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       galleryImages: [],
       localizedContents: []
     },
     {
       id: 3,
       title: 'Private Villa Dining Set',
       description: 'Complete dining room set with table and chairs featuring traditional Eastern woodwork and mother-of-pearl details.',
       category: 'furniture',
       technique: 'Wood Carving & Inlay',
       materials: 'Oak Wood, Mother-of-Pearl, Brass Accents',
       completionDate: new Date('2024-08-10'),
       client: 'Private Collector',
       location: 'Dubai, UAE',
       dimensions: 'Table: 3m x 1.5m, 8 Chairs',
       duration: '4 months',
       isFeatured: false,
       displayOrder: 3,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       galleryImages: [],
       localizedContents: []
     },
     {
       id: 4,
       title: 'Mosque Mihrab Decoration',
       description: 'Sacred geometric mosaic patterns for mosque mihrab, incorporating traditional Islamic calligraphy and star patterns.',
       category: 'mosaic',
       technique: 'Islamic Geometric Mosaic',
       materials: 'Marble, Lapis Lazuli, Gold Leaf, Ceramic',
       completionDate: new Date('2024-07-05'),
       client: 'Al-Noor Mosque Foundation',
       location: 'Amman, Jordan',
       dimensions: '6m x 4m',
       duration: '6 months',
       isFeatured: true,
       displayOrder: 4,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       galleryImages: [],
       localizedContents: []
     },
     {
       id: 5,
       title: 'Executive Office Desk',
       description: 'Handcrafted executive desk with secret compartments and intricate mother-of-pearl geometric patterns.',
       category: 'furniture',
       technique: 'Traditional Joinery & Inlay',
       materials: 'Mahogany, Mother-of-Pearl, Brass Hardware',
       completionDate: new Date('2024-06-15'),
       client: 'Business Executive',
       location: 'London, UK',
       dimensions: '2m x 1m x 0.8m',
       duration: '2 months',
       isFeatured: false,
       displayOrder: 5,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       galleryImages: [],
       localizedContents: []
     },
     {
       id: 6,
       title: 'Cultural Center Wall Installation',
       description: 'Large-scale mosaic wall installation depicting the history of Eastern craftsmanship through various periods.',
       category: 'mosaic',
       technique: 'Contemporary Mosaic Art',
       materials: 'Various Stones, Glass, Metal Accents',
       completionDate: new Date('2024-05-20'),
       client: 'Cultural Heritage Foundation',
       location: 'Istanbul, Turkey',
       dimensions: '15m x 3m',
       duration: '5 months',
       isFeatured: false,
       displayOrder: 6,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       galleryImages: [],
       localizedContents: []
     }
   ];




       this.founders = [
     {
       id: 1,
       name: "Samir Al-Alyan",
       role: "Co-Founder & Master Craftsman",
       bio: "Master craftsman with over 20 years of experience in traditional mosaic art",
       email: "samir@al-furat.com",
       phone: "+963123456789",
       displayOrder: 1,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       socialLinks: [
         {
           id: 1,
           platform: "Facebook",
           url: "https://www.facebook.com/profile.php?id=100002105857162",
           iconClass: "fab fa-facebook",
           displayOrder: 1,
           teamMemberId: 1,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         },
         {
           id: 2,
           platform: "WhatsApp",
           url: 'https://wa.me/qr/2C6ERMFAUPJXK1',
           iconClass: "fab fa-whatsapp",
           displayOrder: 2,
           teamMemberId: 1,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         }
       ],
       localizedContents: []
     },
     {
       id: 2,
       name: "Saeed Al-Alyan",
       role: "Co-Founder & Design Director",
       bio: "Creative director specializing in innovative design solutions",
       email: "saeed@al-furat.com",
       phone: "+963123456790",
       displayOrder: 2,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       socialLinks: [
         {
           id: 3,
           platform: "Facebook",
           url: "https://www.facebook.com/saeed.alian35",
           iconClass: "fab fa-facebook",
           displayOrder: 1,
           teamMemberId: 2,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         },
         {
           id: 4,
           platform: "LinkedIn",
           url: "https://linkedin.com/in/saeed-alyan",
           iconClass: "fab fa-linkedin",
           displayOrder: 2,
           teamMemberId: 2,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         }
       ],
       localizedContents: []
     },
     {
       id: 3,
       name: "Suleiman Al-Alyan",
       role: "Co-Founder & Operations Manager",
       bio: "Operations expert ensuring quality and efficiency in all processes",
       email: "suleiman@al-furat.com",
       phone: "+963123456791",
       displayOrder: 3,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       socialLinks: [
         {
           id: 5,
           platform: "Facebook",
           url: "https://www.facebook.com/profile.php?id=100010629821723",
           iconClass: "fab fa-facebook",
           displayOrder: 1,
           teamMemberId: 3,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         },
         {
           id: 6,
           platform: "Instagram",
           url: "https://instagram.com/suleiman_alyan",
           iconClass: "fab fa-instagram",
           displayOrder: 2,
           teamMemberId: 3,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         }
       ],
       localizedContents: []
     },
     {
       id: 4,
       name: "Salim Al-Alyan",
       role: "Co-Founder & Business Development",
       bio: "Business strategist focused on growth and partnerships",
       email: "salim@al-furat.com",
       phone: "+963123456792",
       displayOrder: 4,
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       socialLinks: [
         {
           id: 7,
           platform: "Facebook",
           url: "https://www.facebook.com/salim.alayan.3",
           iconClass: "fab fa-facebook",
           displayOrder: 1,
           teamMemberId: 4,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         },
         {
           id: 8,
           platform: "Twitter",
           url: "https://twitter.com/salim_alyan",
           iconClass: "fab fa-twitter",
           displayOrder: 2,
           teamMemberId: 4,
           createdAt: new Date(),
           updatedAt: new Date(),
           isDeleted: false,
           isActive: true
         }
       ],
       localizedContents: []
     }
   ];


   this.items.push({
     id: 1,
     text: "Nulla vel sodales tellus...",
     columnsCount: 3,
     rowsCount: 2,
     displayOrder: 4,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [
       {
         id: 2,
         text: "The second best",
         columnsCount: undefined,
         rowsCount: undefined,
         displayOrder: 1,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true,
         parentId: 1,
         parent: undefined,
         subItems: [],
         localizedContents: [],
         galleryImage: mockImage("../../../assets/images/gallery/3.jpg", "Subitem 1")
       },
       {
         id: 3,
         text: "The second best",
         columnsCount: undefined,
         rowsCount: undefined,
         displayOrder: 2,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true,
         parentId: 1,
         parent: undefined,
         subItems: [],
         localizedContents: [],
         galleryImage: mockImage("../../../assets/images/gallery/4.jpg", "Subitem 2")
       },
       {
         id: 4,
         text: "The second best",
         columnsCount: undefined,
         rowsCount: undefined,
         displayOrder: 3,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true,
         parentId: 1,
         parent: undefined,
         subItems: [],
         localizedContents: [],
         galleryImage: mockImage("../../../assets/images/gallery/5.jpg", "Subitem 3")
       }
     ],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/2.jpg", "Main item 1")
   });
   this.items.push({
     id: 5,
     text: undefined,
     columnsCount: 3,
     rowsCount: undefined,
     displayOrder: 1,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/3.jpg", "Item 2")
   });
   this.items.push({
     id: 6,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 2,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/4.jpg", "Item 3")
   });
   this.items.push({
     id: 7,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 3,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/5.jpg", "Item 4")
   });
   this.items.push({
     id: 8,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 5,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/6.jpg", "Item 5")
   });
   this.items.push({
     id: 9,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 6,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/7.jpg", "Item 6")
   });
   this.items.push({
     id: 10,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 7,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/8.jpg", "Item 7")
   });
   this.items.push({
     id: 11,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 8,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/9.jpg", "Item 8")
   });
   this.items.push({
     id: 12,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 9,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/10.jpg", "Item 9")
   });
   this.items.push({
     id: 13,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 10,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/11.jpg", "Item 10")
   });
   this.items.push({
     id: 14,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 11,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/12.jpg", "Item 11")
   });
   this.items.push({
     id: 15,
     text: undefined,
     columnsCount: undefined,
     rowsCount: undefined,
     displayOrder: 12,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     parentId: undefined,
     parent: undefined,
     subItems: [],
     localizedContents: [],
     galleryImage: mockImage("../../../assets/images/gallery/13.jpg", "Item 12")
   });



     this.blogPosts = [
     {
       id: 1,
       title: 'The Art of Damascus Mosaic: A Timeless Tradition',
       excerpt: 'Discover the intricate world of Damascus mosaic art, where each piece tells a story of cultural heritage and masterful craftsmanship.',
       content: 'Full article content here...',
       author: 'Samir Al-Alyan',
       publishDate: new Date('2024-12-15'),
       category: 'craftsmanship',
       tags: 'mosaic, damascus, tradition',
       readTime: 8,
       isFeatured: true,
       displayOrder: 1,
       slug: 'damascus-mosaic-tradition',
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       localizedContents: []
     },
     {
       id: 2,
       title: 'Mother-of-Pearl Inlay: The Jewel of Eastern Furniture',
       excerpt: 'Learn about the delicate art of mother-of-pearl inlay that has adorned Eastern furniture for centuries.',
       content: 'Full article content here...',
       author: 'Ahmad Hassan',
       publishDate: new Date('2024-12-10'),
       category: 'craftsmanship',
       tags: 'inlay, mother-of-pearl, furniture',
       readTime: 6,
       isFeatured: false,
       displayOrder: 2,
       slug: 'mother-of-pearl-inlay-furniture',
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       localizedContents: []
     },
     {
       id: 3,
       title: 'Preserving Cultural Heritage Through Craftsmanship',
       excerpt: 'How traditional Eastern crafts serve as guardians of cultural identity and historical memory.',
       content: 'Full article content here...',
       author: 'Layla Mansour',
       publishDate: new Date('2024-12-05'),
       category: 'heritage',
       tags: 'heritage, culture, preservation',
       readTime: 10,
       isFeatured: true,
       displayOrder: 3,
       slug: 'preserving-cultural-heritage-craftsmanship',
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       localizedContents: []
     },
     {
       id: 4,
       title: 'Step-by-Step: Creating Your First Mosaic Pattern',
       excerpt: 'A beginner-friendly guide to creating beautiful mosaic patterns using traditional techniques.',
       content: 'Full article content here...',
       author: 'Fatima Al-Zahra',
       publishDate: new Date('2024-11-28'),
       category: 'tutorials',
       tags: 'tutorial, mosaic, beginner',
       readTime: 12,
       isFeatured: false,
       displayOrder: 4,
       slug: 'creating-first-mosaic-pattern',
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       localizedContents: []
     },
     {
       id: 5,
       title: 'The Symbolism Behind Eastern Geometric Patterns',
       excerpt: 'Explore the deep spiritual and cultural meanings embedded in traditional Eastern geometric designs.',
       content: 'Full article content here...',
       author: 'Omar Khalil',
       publishDate: new Date('2024-11-20'),
       category: 'heritage',
       tags: 'patterns, symbolism, geometry',
       readTime: 7,
       isFeatured: false,
       displayOrder: 5,
       slug: 'eastern-geometric-patterns-symbolism',
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       localizedContents: []
     },
     {
       id: 6,
       title: 'From Workshop to Masterpiece: The Al-Furat Process',
       excerpt: 'Take a behind-the-scenes look at how our artisans transform raw materials into works of art.',
       content: 'Full article content here...',
       author: 'Saeed Al-Alyan',
       publishDate: new Date('2024-11-15'),
       category: 'craftsmanship',
       tags: 'process, workshop, artisans',
       readTime: 9,
       isFeatured: true,
       displayOrder: 6,
       slug: 'workshop-to-masterpiece-al-furat-process',
       createdAt: new Date(),
       updatedAt: new Date(),
       isDeleted: false,
       isActive: true,
       localizedContents: []
     }
   ];


   this.members.push({
     id: 1,
     name: "Samir Al-Alyan",
     role: "Founder",
     bio: "Experienced founder with deep knowledge in traditional craftsmanship",
     email: "samir@al-furat.com",
     phone: "+963123456789",
     displayOrder: 1,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     socialLinks: [
       {
         id: 1,
         platform: "Facebook",
         url: "https://www.facebook.com/profile.php?id=100002105857162",
         iconClass: "fab fa-facebook",
         displayOrder: 1,
         teamMemberId: 1,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true
       },
       {
         id: 2,
         platform: "WhatsApp",
         url: 'https://wa.me/qr/2C6ERMFAUPJXK1',
         iconClass: "fab fa-whatsapp",
         displayOrder: 2,
         teamMemberId: 1,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true
       }
     ],
     localizedContents: []
   });

   this.members.push({
     id: 2,
     name: "Saeed Al-Alyan",
     role: "Founder",
     bio: "Creative founder specializing in innovative design solutions",
     email: "saeed@al-furat.com",
     phone: "+963123456790",
     displayOrder: 2,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     socialLinks: [
       {
         id: 3,
         platform: "Facebook",
         url: "https://www.facebook.com/saeed.alian35",
         iconClass: "fab fa-facebook",
         displayOrder: 1,
         teamMemberId: 2,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true
       }
     ],
     localizedContents: []
   });

   this.members.push({
     id: 3,
     name: "Suleiman Al-Alyan",
     role: "Founder",
     bio: "Technical founder with expertise in modern manufacturing",
     email: "suleiman@al-furat.com",
     phone: "+963123456791",
     displayOrder: 3,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     socialLinks: [
       {
         id: 4,
         platform: "Facebook",
         url: "https://www.facebook.com/profile.php?id=100010629821723",
         iconClass: "fab fa-facebook",
         displayOrder: 1,
         teamMemberId: 3,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true
       }
     ],
     localizedContents: []
   });

   this.members.push({
     id: 4,
     name: "Salim Al-Alyan",
     role: "Founder",
     bio: "Business founder focused on strategic partnerships and growth",
     email: "salim@al-furat.com",
     phone: "+963123456792",
     displayOrder: 4,
     createdAt: new Date(),
     updatedAt: new Date(),
     isDeleted: false,
     isActive: true,
     socialLinks: [
       {
         id: 5,
         platform: "Facebook",
         url: "https://www.facebook.com/salim.alayan.3",
         iconClass: "fab fa-facebook",
         displayOrder: 1,
         teamMemberId: 4,
         createdAt: new Date(),
         updatedAt: new Date(),
         isDeleted: false,
         isActive: true
       }
     ],
     localizedContents: []
   });

 */
