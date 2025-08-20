using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Data;

public static class DbInitializer
{
    public static async Task SeedMembers(IServiceScope serviceScope)
    {
        var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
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

    public static async Task SeedGalleryItems(IServiceScope serviceScope)
    {
        await using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        string dirctoryPath = Path.Combine(env.WebRootPath, "images/gallery/");

        List<Image> images = [];
        List<FileStream> fileStreams = [];
        for (int i = 2; i <= 15; i++)
        {
            var path = Path.Combine(dirctoryPath, $"{i}.jpg");
            FileStream stream = new(path, FileMode.Open, FileAccess.Read);

            IFormFile formFile = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(stream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };
            fileStreams.Add(stream);
            var image = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(formFile));
            images.Add(image);
        }

        List<GalleryItem> galleryItems =
            [
                new GalleryItem() {
                    ColumnsCount = 3,
                    RowsCount = 2,
                    DisplayOrder = 4,
                    GalleryImage = images[0]
                },
                new GalleryItem() {
                    ColumnsCount = 3,
                    DisplayOrder = 1,
                    GalleryImage = images[2]
                },
                new GalleryItem() {
                    DisplayOrder = 2,
                    GalleryImage = images[3]
                },
                new GalleryItem() {
                    DisplayOrder = 3,
                    GalleryImage = images[4]
                },
                new GalleryItem() {
                    DisplayOrder = 5,
                    GalleryImage = images[5]
                },
                new GalleryItem() {
                    DisplayOrder = 6,
                    GalleryImage = images[6]
                },
                new GalleryItem() {
                    DisplayOrder = 7,
                    GalleryImage = images[7]
                },
                new GalleryItem() {
                    DisplayOrder = 8,
                    GalleryImage = images[8]
                },
                new GalleryItem() {
                    DisplayOrder = 9,
                    GalleryImage = images[9]
                },
                new GalleryItem() {
                    DisplayOrder = 10,
                    GalleryImage = images[10]
                },
                new GalleryItem() {
                    DisplayOrder = 11,
                    GalleryImage = images[11]
                },
                new GalleryItem() {
                    DisplayOrder = 12,
                    GalleryImage = images[12]
                },
                new GalleryItem() {
                    DisplayOrder = 13,
                    GalleryImage = images[13]
                }
            ];
        galleryItems[0].SubItems.Add(galleryItems[1]);
        galleryItems[0].SubItems.Add(galleryItems[2]);
        galleryItems[0].SubItems.Add(galleryItems[3]);
        galleryItems[0].SubItems.Add(galleryItems[4]);

        await context.GalleryItems.AddRangeAsync(galleryItems);
        await context.SaveChangesAsync();
        fileStreams.ForEach(stream => stream.Dispose());
    }

    public static async Task SeedWorkProjects(IServiceScope serviceScope)
    {
        await using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        string dirctoryPath = Path.Combine(env.WebRootPath, "images/gallery/");

        List<Image> images = [];
        List<FileStream> fileStreams = [];
        for (int i = 2; i <= 15; i++)
        {
            var path = Path.Combine(dirctoryPath, $"{i}.jpg");
            FileStream stream = new(path, FileMode.Open, FileAccess.Read);

            IFormFile formFile = new FormFile(stream, 0, stream.Length, null, Path.GetFileName(stream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };
            fileStreams.Add(stream);
            var image = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(formFile));
            images.Add(image);
        }

        /*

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
   ];


*/

        List<WorkProject> workProjects =
        [
            new WorkProject()
    {
        CompletionDate = DateTime.UtcNow.AddDays(-5),
        Client = "Syrian Ministry of Culture",
        Dimensions = new Dimension(15, 3, 0),
        Duration = TimeSpan.FromDays(30 * 5),
        MainImage = images[0],
        GalleryImages = [images[0], images[1], images[2]],
        WorkProjectTranslations =
        [
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.En,
                Title = "Damascus Palace Restoration",
                Description = "Complete restoration of traditional mosaic work in a historic Damascus palace, featuring geometric patterns and calligraphy.",
                Technique = "Traditional Damascus Mosaic",
                Materials = "Marble, Mother-of-Pearl, Ebony Wood, Gold Leaf",
                Location = "Damascus, Syria",
            },
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.Ar,
                Title = "ترميم قصر دمشق",
                Description = "ترميم كامل لأعمال الفسيفساء التقليدية في قصر دمشقي تاريخي، مع أنماط هندسية وزخارف خطية.",
                Technique = "فسيفساء دمشقية تقليدية",
                Materials = "رخام، صدف، خشب الأبنوس، أوراق ذهبية",
                Location = "دمشق، سوريا",
            }
        ]
    },
    new WorkProject()
    {
        CompletionDate = DateTime.UtcNow.AddDays(-2000),
        Dimensions = new Dimension(25, 25, 0),
        Duration = TimeSpan.FromDays(30 * 8),
        MainImage = images[3],
        GalleryImages = [images[3], images[4], images[5]],
        WorkProjectTranslations =
        [
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.En,
                Title = "Cultural Center Wall Installation",
                Description = "Large-scale mosaic wall installation depicting the history of Eastern craftsmanship through various periods.",
                Technique = "Contemporary Mosaic Art",
                Materials = "Various Stones, Glass, Metal Accents",
                Location = "Damascus, Syria",
            },
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.Ar,
                Title = "تركيب جدار لمركز ثقافي",
                Description = "تركيب فسيفساء جدارية كبيرة تصور تاريخ الحرفية الشرقية عبر عصور مختلفة.",
                Technique = "فن الفسيفساء المعاصر",
                Materials = "أحجار متنوعة، زجاج، لمسات معدنية",
                Location = "دمشق، سوريا",
            }
        ]
    },
    new WorkProject()
    {
        CompletionDate = DateTime.UtcNow.AddDays(-56),
        Client = "Business Executive",
        Dimensions = new Dimension(2, 1, 0.8m),
        Duration = TimeSpan.FromDays(30 * 2),
        MainImage = images[6],
        GalleryImages = [images[6], images[7], images[8]],
        WorkProjectTranslations =
        [
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.En,
                Title = "Executive Office Desk",
                Description = "Handcrafted executive desk with secret compartments and intricate mother-of-pearl geometric patterns.",
                Technique = "Traditional Joinery & Inlay",
                Materials = "Mahogany, Mother-of-Pearl, Brass Hardware",
                Location = "Damascus, Syria",
            },
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.Ar,
                Title = "مكتب تنفيذي",
                Description = "مكتب يدوي الصنع مع أدراج سرية وزخارف هندسية معقدة من الصدف.",
                Technique = "نجارة تقليدية وتطعيم",
                Materials = "ماهوجني، صدف، إكسسوارات نحاسية",
                Location = "دمشق، سوريا",
            }
        ]
    },
    new WorkProject()
    {
        CompletionDate = DateTime.UtcNow.AddDays(-20),
        Client = "Private Collector",
        Dimensions = new Dimension(3, 1.5m, 8),
        Duration = TimeSpan.FromDays(30 * 4),
        MainImage = images[9],
        GalleryImages = [images[9], images[10], images[11]],
        WorkProjectTranslations =
        [
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.En,
                Title = "Private Villa Dining Set",
                Description = "Complete dining room set with table and chairs featuring traditional Eastern woodwork and mother-of-pearl details.",
                Technique = "Wood Carving & Inlay",
                Materials = "Oak Wood, Mother-of-Pearl, Brass Accents",
                Location = "Damascus, Syria",
            },
            new WorkProjectTranslation() {
                LanguageCode = LanguageCode.Ar,
                Title = "طقم طعام لفيلا خاصة",
                Description = "طقم كامل لغرفة الطعام مع طاولة وكراسي تتميز بأعمال خشبية شرقية تقليدية وتفاصيل من الصدف.",
                Technique = "نحت الخشب والتطعيم",
                Materials = "خشب بلوط، صدف، لمسات نحاسية",
                Location = "دمشق، سوريا",
            }
        ]
    }
        ];

        await context.WorkProjects.AddRangeAsync(workProjects);
        await context.SaveChangesAsync();
        fileStreams.ForEach(stream => stream.Dispose());
    }

    public static async Task Initialize(IServiceScope serviceScope)
    {
        using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (context.TeamMembers.Any() == false)
        {
            await SeedMembers(serviceScope);
        }

        if (context.GalleryItems.Any() == false)
        {
            await SeedGalleryItems(serviceScope);
        }

        if (context.WorkProjects.Any() == false)
        {
            await SeedWorkProjects(serviceScope);
        }
        return;
    }
}

/* 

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
*/
