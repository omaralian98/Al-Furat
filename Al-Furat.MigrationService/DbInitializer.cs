using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Enums;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.User;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Al_Furat.MigrationService;

public static class DbInitializer
{
    private static async Task SeedMembers(IServiceScope serviceScope)
    {
        var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        string dirctoryPath = Path.Combine(env.ContentRootPath, "images/founders-pictures/");

        string smirProfileImagePath = Path.Combine(dirctoryPath, "samir.jpg");
        await using FileStream smirStream = new(smirProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile smirProfileFormFile =
            new FormFile(smirStream, 0, smirStream.Length, null, Path.GetFileName(smirStream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        string saeedProfileImagePath = Path.Combine(dirctoryPath, "saeed.jpg");
        await using FileStream saeedStream = new(saeedProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile saeedProfileFormFile =
            new FormFile(saeedStream, 0, saeedStream.Length, null, Path.GetFileName(saeedStream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        string suleimanProfileImagePath = Path.Combine(dirctoryPath, "suleiman.jpg");
        await using FileStream suleimanStream = new(suleimanProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile suleimanProfileFormFile =
            new FormFile(suleimanStream, 0, suleimanStream.Length, null, Path.GetFileName(suleimanStream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        string salimProfileImagePath = Path.Combine(dirctoryPath, "salim.jpg");
        await using FileStream salimStream = new(salimProfileImagePath, FileMode.Open, FileAccess.Read);

        IFormFile salimProfileFormFile =
            new FormFile(salimStream, 0, salimStream.Length, null, Path.GetFileName(salimStream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        var smirProfileImage = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(smirProfileFormFile));
        var saeedProfileImage =
            await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(saeedProfileFormFile));
        var suleimanProfileImage =
            await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(suleimanProfileFormFile));
        var salimProfileImage =
            await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(salimProfileFormFile));

        List<TeamMember> teamMembers =
        [
            new TeamMember()
            {
                Phone = "+963 933 457 088",
                ProfileImage = new Image() { ImageId = smirProfileImage.Id },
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
                        Url = "https://wa.me/963933457088"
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
                ProfileImage = new Image() { ImageId = saeedProfileImage.Id },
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
                ProfileImage = new Image() { ImageId = suleimanProfileImage.Id },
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
                ProfileImage = new Image() { ImageId = salimProfileImage.Id },
                SocialLinks =
                [
                    new SocialLink()
                    {
                        Platform = Platform.Facebook,
                        Url = "https://www.facebook.com/salim.alayan.3"
                    },
                    new SocialLink()
                    {
                        Platform = Platform.WhatsApp,
                        Url = "https://wa.me/936937962090"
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

    private static async Task SeedGalleryItems(IServiceScope serviceScope)
    {
        var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        string dirctoryPath = Path.Combine(env.ContentRootPath, "images/gallery/");

        List<GalleryItem> galleryItems = [];
        List<Image> images = [];
        List<FileStream> fileStreams = [];
        for (int i = 1; i <= 40; i++)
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
            images.Add(new Image() { ImageId = image.Id });
            galleryItems.Add(new GalleryItem
            {
                Image = new Image() { ImageId = image.Id }
            });
        }

        await context.GalleryItems.AddRangeAsync(galleryItems);
        await context.SaveChangesAsync();
        fileStreams.ForEach(stream => stream.Dispose());


        await context.GalleryConfigurations.AddAsync(new GalleryConfiguration()
        {
            PageSize = 20,
            Gutter = 3,
            PercentPosition = false,
            ColumnWidth = 270,
            FitWidth = true,
            HorizontalOrder = true
        });

        await context.CompanyProfiles.AddAsync(new CompanyProfile()
        {
            Email = "Alfurat@alfurat.com",
            Phone = "+936 937 962 090",
            CompanyProfileTranslations =
            [
                new CompanyProfileTranslation()
                {
                    LanguageCode = LanguageCode.En,
                    Name = "Al-Furat Orientals",
                    Location = "Syria - Damascus"
                },
                new CompanyProfileTranslation()
                {
                    LanguageCode = LanguageCode.Ar,
                    Name = "الفرات للشرقيات",
                    Location = "سوريا - دمشق"
                }
            ],
            SocialLinks =
            [
                new SocialLink()
                {
                    Platform = Platform.Facebook,
                    Url = "https://www.facebook.com/smiralian72"
                },
                new SocialLink()
                {
                    Platform = Platform.WhatsApp,
                    Url = "https://wa.me/936937962090"
                },
                new SocialLink()
                {
                    Platform = Platform.Instagram,
                    Url = "https://instagram.com"
                },
                new SocialLink()
                {
                    Platform = Platform.Twitter,
                    Url = "https://twitter.com"
                }
            ]
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedWorkProjects(IServiceScope serviceScope)
    {
        var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        string dirctoryPath = Path.Combine(env.ContentRootPath, "images/gallery/");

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
            images.Add(new Image() { ImageId = image.Id });
        }

        List<WorkProject> workProjects =
        [
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-5),
                Client = "Syrian Ministry of Culture",
                Dimensions = "15 × 3",
                Duration = TimeSpan.FromDays(30 * 5),
                MainImage = images[0],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Damascus Palace Restoration",
                        Excerpt =
                            "Restoration of a historic Damascus palace mosaic with geometric patterns and calligraphy.",
                        Description =
                            "Complete restoration of traditional mosaic work in a historic Damascus palace. The project included documenting original patterns, sourcing period-appropriate materials, and in-situ conservation. Our team re-laid missing tesserae, stabilized weakened substrates, and re-gilded calligraphic inlays, ensuring historical accuracy and longevity.",
                        Technique = "Traditional Damascus Mosaic",
                        Materials = "Marble, Mother-of-Pearl, Ebony Wood, Gold Leaf",
                        Location = "Damascus, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "For centuries, Damascus mosaic has embodied the patience and precision of Eastern craftsmanship. In this project, we began by surveying the site and documenting every surviving motif, border, and calligraphic detail. This record became the foundation for ethical conservation—minimizing intervention and maximizing authenticity."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[1] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 3, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "Material selection adhered to historical compatibility. Marble tesserae were chosen to match the chromatic spectrum of the original palette, while mother‑of‑pearl inserts were cut with micro‑chisels to retain the sparkle without overwhelming adjacent fields. Reversible, conservation‑grade binders were used to ensure future maintainability."
                                },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 4, ContentBlockType = ContentBlockType.Link,
                                    Content = "https://en.wikipedia.org/wiki/Damascus"
                                },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 5, ContentBlockType = ContentBlockType.VideoLink,
                                    Content = "https://www.youtube.com/embed/dQw4w9WgXcQ"
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 6, ContentBlockType = ContentBlockType.Image, Image = images[2] },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "ترميم قصر دمشق",
                        Excerpt = "ترميم فسيفساء قصر دمشقي تاريخي بأنماط هندسية وزخارف خطية.",
                        Description =
                            "ترميم كامل لأعمال الفسيفساء التقليدية في قصر دمشقي تاريخي. شمل المشروع توثيق الأنماط الأصلية، وتأمين مواد مطابقة للعصر، وأعمال ترميم موقعي. قمنا بإعادة تثبيت القطع المفقودة، وتقوية الطبقات الضعيفة، وإعادة تذهيب الزخارف الخطية مع الحفاظ على الدقة التاريخية والمتانة.",
                        Technique = "فسيفساء دمشقية تقليدية",
                        Materials = "رخام، صدف، خشب الأبنوس، أوراق ذهبية",
                        Location = "دمشق، سوريا",
                    }
                ]
            },
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-2000),
                Client = "Damascus Cultural Center",
                Dimensions = "25 × 25",
                Duration = TimeSpan.FromDays(30 * 8),
                MainImage = images[3],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Cultural Center Wall Installation",
                        Excerpt = "Large mosaic wall narrating Eastern craftsmanship across eras.",
                        Description =
                            "Large-scale mosaic wall installation depicting the history of Eastern craftsmanship across various eras. We designed thematic panels, integrated mixed media accents, and executed on-site assembly with precise alignment across 25 meters. The composition balances narrative scenes with geometric fields for a unified visual journey.",
                        Technique = "Contemporary Mosaic Art",
                        Materials = "Various Stones, Glass, Metal Accents",
                        Location = "Damascus, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "The cultural center commission required a narrative that flows across 25 meters without visual fatigue. We divided the wall into epochs—each with its own tessellation logic—yet maintained a unifying rhythm through repeating anchor motifs and a restrained metallic accent layer."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[4] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 3, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "Installation was phased to preserve alignment tolerances. Dry‑fitted templates preceded each section. Custom spacers maintained grout corridors, preventing creep in long runs. Lighting studies were performed to reduce glare, especially over high‑contrast fields."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 4, ContentBlockType = ContentBlockType.Image, Image = images[5] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 5, ContentBlockType = ContentBlockType.Link,
                                    Content = "https://example.com/cultural-center-spec"
                                },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "تركيب جدار لمركز ثقافي",
                        Excerpt = "جدارية فسيفساء كبيرة تروي مسيرة الحرف الشرقية عبر العصور.",
                        Description =
                            "تركيب فسيفساء جدارية كبيرة تصور تاريخ الحرفية الشرقية عبر عصور مختلفة. قمنا بتصميم لوحات موضوعية ودمج خامات متعددة وإجراء التركيب الموقعي مع محاذاة دقيقة على امتداد 25 متراً، بحيث يجمع العمل بين مشاهد سردية ومساحات هندسية بتناغم بصري واحد.",
                        Technique = "فن الفسيفساء المعاصر",
                        Materials = "أحجار متنوعة، زجاج، لمسات معدنية",
                        Location = "دمشق، سوريا",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "This executive desk balances discrete engineering with classical ornament. Drawer carcasses ride on concealed runners; tolerances were tuned after finishing to avoid seasonal binding. Secret compartments are articulated with magnetic latches hidden behind inlay medallions."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[7] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 3, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "The inlay field adopts a star lattice proportioned on simple ratios to maintain calm repetition. Mother‑of‑pearl was book‑matched for consistent iridescence across the writing surface. Coats of oil‑varnish were burnished to a satin that resists fingerprints yet honors the grain."
                                },
                            ]
                        }
                    }
                ]
            },
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-56),
                Client = "Business Executive",
                Dimensions = "2 × 1 × 0.8",
                Duration = TimeSpan.FromDays(30 * 2),
                MainImage = images[6],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Executive Office Desk",
                        Excerpt = "Handcrafted executive desk with secret compartments and mother-of-pearl inlay.",
                        Description =
                            "Handcrafted executive desk featuring precision joinery, soft-close mechanisms, and concealed compartments. The surface showcases intricate mother-of-pearl tessellations framed with fine brass lines, finished with durable oils for daily use in a high-traffic office.",
                        Technique = "Traditional Joinery & Inlay",
                        Materials = "Mahogany, Mother-of-Pearl, Brass Hardware",
                        Location = "Damascus, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                // Project 4 blocks
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "The dining suite revisits Levantine arabesque without pastiche. Chair backs were carved with relief shallow enough to avoid snagging fabrics, and seat ergonomics were refined from cardboard mockups to hardwood prototypes before carving."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[10] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 3, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "Edges received inlay borders that echo the table’s central panel; this ensured thematic continuity without overwhelming the room. Final finishes were cured under controlled humidity to harden fully before delivery."
                                },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "مكتب تنفيذي",
                        Excerpt = "مكتب يدوي الصنع مع أدراج سرية وتطعيم دقيق بالصدف.",
                        Description =
                            "مكتب يدوي الصنع يتميز بوصلات نجارة دقيقة وآليات إغلاق ناعمة وأدراج مخفية. يتضمن السطح زخارف فسيفسائية من الصدف بإطارات نحاسية رفيعة، مع تشطيب زيتي متين للاستخدام اليومي في بيئة مكتبية.",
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
                Dimensions = "3 × 1.5 × 8",
                Duration = TimeSpan.FromDays(30 * 4),
                MainImage = images[9],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Private Villa Dining Set",
                        Excerpt = "Bespoke dining set with Eastern woodwork and mother-of-pearl detailing.",
                        Description =
                            "Complete dining room set comprising a large table and eight chairs, hand-carved with arabesque motifs and refined inlay borders. Designed for heirloom longevity, the set integrates ergonomic considerations with museum-grade finishes.",
                        Technique = "Wood Carving & Inlay",
                        Materials = "Oak Wood, Mother-of-Pearl, Brass Accents",
                        Location = "Damascus, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                // Project 5 blocks
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "Mihrab consolidation began with a condition report and salt mapping. After desalination rounds, friable mortar was injected with lime‑based grouts compatible with the historic substrate. Missing stars were recut and keyed to lock without stressing adjacent pieces."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[13] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 3, ContentBlockType = ContentBlockType.Link,
                                    Content = "https://icom.museum/en/"
                                },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "طقم طعام لفيلا خاصة",
                        Excerpt = "طقم طعام فاخر بزخارف خشبية شرقية وتفاصيل تطعيم بالصدف.",
                        Description =
                            "طقم كامل لغرفة الطعام يتضمن طاولة كبيرة وثماني كراسٍ بنقوش عربية دقيقة وحدود تطعيم راقية. صُمم للدوام عبر الأجيال مع تشطيبات عالية الجودة واعتبارات مريحة.",
                        Technique = "نحت الخشب والتطعيم",
                        Materials = "خشب بلوط، صدف، لمسات نحاسية",
                        Location = "دمشق، سوريا",
                    }
                ]
            },
            // New seeded projects
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-365),
                Client = "Al-Omari Mosque",
                Dimensions = "4.5 × 2.2 × 0.3",
                Duration = TimeSpan.FromDays(30 * 6),
                MainImage = images[12],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Mihrab Inlay Restoration",
                        Excerpt = "Restoration of a historic mihrab with stone mosaic and inlaid mother-of-pearl.",
                        Description =
                            "Structural stabilization and re-inlaying of mihrab surfaces with marble tesserae and mother-of-pearl stars. Conservation-grade adhesives and reversible methods used per ICOM standards.",
                        Technique = "Stone Mosaic & Inlay",
                        Materials = "Marble, Mother-of-Pearl, Lime Mortar",
                        Location = "Homs, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                // Project 6 blocks
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "Marquetry panels combined walnut, maple, and ebony veneers. Patterns were cut on a chevalet‑style saw for tight seams; seams were hot‑ironed to level before pressing. Concealed cleats allow seasonal movement while keeping panels visually floating."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[11] },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "ترميم محراب مزخرف",
                        Excerpt = "ترميم محراب تاريخي بفسيفساء حجرية وتطعيم بالصدف.",
                        Description =
                            "تدعيم بنيوي وإعادة تطعيم أسطح المحراب بقطع رخامية ونجوم من الصدف. استخدمت مواد لاصقة ذات جودة حفظية وطرق قابلة للعكس وفق معايير ICOM.",
                        Technique = "فسيفساء حجرية وتطعيم",
                        Materials = "رخام، صدف، ملاط كلسي",
                        Location = "حمص، سوريا",
                    }
                ]
            },
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-780),
                Client = "Boutique Hotel",
                Dimensions = "10 × 3 × 0.2",
                Duration = TimeSpan.FromDays(30 * 7),
                MainImage = images[11],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Lobby Marquetry Panels",
                        Excerpt = "Custom marquetry panels with geometric tessellations for hotel lobby.",
                        Description =
                            "A series of veneered panels combining walnut, maple, and ebony veneers cut with precision jigs. Installed with concealed mounts to create a floating-wall effect.",
                        Technique = "Marquetry & Veneering",
                        Materials = "Walnut, Maple, Ebony, Adhesives",
                        Location = "Damascus, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                // Project 7 blocks
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "Display cases were designed as protective instruments first. The shell isolates microclimate, while AR glass preserves clarity. Inlay borders use subdued contrast to avoid stealing attention from artifacts."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[5] },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "ألواح تطعيم لردهة فندق",
                        Excerpt = "ألواح تطعيم مخصصة بأنساق هندسية لردهة فندق.",
                        Description =
                            "مجموعة من الألواح المغشاة تجمع بين قشور الجوز والقيقب والأبنوس بقطع دقيقة. تم التركيب بمثبتات مخفية لإظهار تأثير الجدار العائم.",
                        Technique = "تطعيم وقشرة خشبية",
                        Materials = "جوز، قيقب، أبنوس، لواصق",
                        Location = "دمشق، سوريا",
                    }
                ]
            },
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-120),
                Client = "National Heritage Museum",
                Dimensions = "6 × 2.4 × 0.6",
                Duration = TimeSpan.FromDays(30 * 3),
                MainImage = images[5],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Museum Display Cases",
                        Excerpt = "Handcrafted display cases with UV-protective glazing and inlay borders.",
                        Description =
                            "Museum-grade cases built with controlled ventilation, microclimate seals, and inlaid borders to echo exhibit themes. Includes discrete LED lighting and anti-reflective glass.",
                        Technique = "Cabinetry & Inlay",
                        Materials = "Oak, Brass, AR Glass, LEDs",
                        Location = "Damascus, Syria",
                        WorkProjectContent = new WorkProjectContent()
                        {
                            WorkProjectContentBlocks =
                            [
                                // Project 8 blocks
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 1, ContentBlockType = ContentBlockType.Text,
                                    Content =
                                        "A boutique chess set: the board’s squares are alternated between pearl and hardwood, and the turned pieces receive capped inlays. The set ships in a fitted presentation case with felted cradles."
                                },
                                new WorkProjectContentBlock
                                    { DisplayOrder = 2, ContentBlockType = ContentBlockType.Image, Image = images[2] },
                                new WorkProjectContentBlock
                                {
                                    DisplayOrder = 3, ContentBlockType = ContentBlockType.VideoLink,
                                    Content = "https://www.youtube.com/embed/5NV6Rdv1a3I"
                                },
                            ]
                        }
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "خزائن عرض متحفية",
                        Excerpt = "خزائن عرض يدوية بزجاج مقاوم للأشعة وتطعيم محيط.",
                        Description =
                            "خزائن عالية المواصفات بتهوية مضبوطة وأختام مناخية دقيقة وحدود تطعيم تعكس موضوع المعروضات. تتضمن إضاءة LED خفية وزجاجاً مضاداً للانعكاس.",
                        Technique = "خزائن خشبية وتطعيم",
                        Materials = "بلوط، نحاس، زجاج مضاد للانعكاس، LED",
                        Location = "دمشق، سوريا",
                    }
                ]
            },
            new WorkProject()
            {
                CompletionDate = DateTime.UtcNow.AddDays(-15),
                Client = "Private Commission",
                Dimensions = "0.6 × 0.6 × 0.1",
                Duration = TimeSpan.FromDays(30 * 1),
                MainImage = images[2],

                WorkProjectTranslations =
                [
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Inlaid Chess Set",
                        Excerpt = "Hand-inlaid chessboard and pieces with pearl and hardwoods.",
                        Description =
                            "A boutique chess set: inlaid board with alternating pearl and hardwood squares, and hand-turned pieces with inlay caps. Supplied in a fitted presentation box.",
                        Technique = "Turning & Inlay",
                        Materials = "Mother-of-Pearl, Walnut, Maple",
                        Location = "Damascus, Syria",
                    },
                    new WorkProjectTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "طقم شطرنج مطعّم",
                        Excerpt = "رقعة شطرنج وقطع مطعّمة بالصدف والأخشاب الصلبة.",
                        Description =
                            "طقم شطرنج فاخر: رقعة مطعّمة بمربعات من الصدف والأخشاب الصلبة، وقطع خشبية مُشكّلة يدوياً مع تيجان مطعّمة. يُقدّم ضمن صندوق عرض مبطن.",
                        Technique = "خراطة وتطعيم",
                        Materials = "صدف، جوز، قيقب",
                        Location = "دمشق، سوريا",
                    }
                ]
            }
        ];

        await context.WorkProjects.AddRangeAsync(workProjects);
        await context.SaveChangesAsync();

        await context.SaveChangesAsync();


        fileStreams.ForEach(stream => stream.Dispose());
    }

    private static async Task SeedBlogPosts(IServiceScope serviceScope)
    {
        var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var imageProvider = serviceScope.ServiceProvider.GetRequiredService<IImageService>();
        var env = serviceScope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        string directoryPath = Path.Combine(env.ContentRootPath, "images/gallery");

        string post1Path = Path.Combine(directoryPath, "1.jpg");
        await using FileStream post1Stream = new(post1Path, FileMode.Open, FileAccess.Read);
        IFormFile post1FormFile =
            new FormFile(post1Stream, 0, post1Stream.Length, null, Path.GetFileName(post1Stream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        string post2Path = Path.Combine(directoryPath, "2.jpg");
        await using FileStream post2Stream = new(post2Path, FileMode.Open, FileAccess.Read);
        IFormFile post2FormFile =
            new FormFile(post2Stream, 0, post2Stream.Length, null, Path.GetFileName(post2Stream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        string post3Path = Path.Combine(directoryPath, "3.jpg");
        await using FileStream post3Stream = new(post3Path, FileMode.Open, FileAccess.Read);
        IFormFile post3FormFile =
            new FormFile(post3Stream, 0, post3Stream.Length, null, Path.GetFileName(post3Stream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        string post4Path = Path.Combine(directoryPath, "4.jpg");
        await using FileStream post4Stream = new(post4Path, FileMode.Open, FileAccess.Read);
        IFormFile post4FormFile =
            new FormFile(post4Stream, 0, post4Stream.Length, null, Path.GetFileName(post4Stream.Name))
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

        var post1Image = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(post1FormFile));
        var post2Image = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(post2FormFile));
        var post3Image = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(post3FormFile));
        var post4Image = await imageProvider.UploadImageAsyncReturnImage(new ImageUploadDto(post4FormFile));

        List<BlogPost> blogPosts =
        [
            new BlogPost()
            {
                Author = "Al-Furat Team",
                PublishDate = DateTime.UtcNow.AddDays(-30),
                ReadTimeInMinutes = 6,
                FeaturedImage = new Image() { ImageId = post1Image.Id },
                BlogPostTranslations =
                [
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Handcrafted Inlay: The Story Behind Our Technique",
                        Excerpt = "A short overview of the inlay technique we use and how it shapes our work.",
                        Content =
                            "Our inlay technique blends centuries-old craftsmanship with precise modern tooling. We begin by selecting premium woods, then carefully rout and fit each piece by hand to create durable, detailed patterns that last generations."
                    },
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "النتائج اليدوية: قصة تقنية الإدخال لدينا",
                        Excerpt = "نظرة سريعة على تقنية الإدخال التي نستخدمها وكيف تؤثر على أعمالنا.",
                        Content =
                            "تجمع تقنية الإدخال لدينا بين الحرفية القديمة وأدوات دقيقة حديثة. نبدأ باختيار أخشاب عالية الجودة، ثم نقوم بنقش وتثبيت كل قطعة يدويًا لابتكار نقوش متينة وتفصيلية تدوم لأجيال."
                    }
                ]
            },
            new BlogPost()
            {
                Author = "Al-Furat Team",
                PublishDate = DateTime.UtcNow.AddDays(-20),
                ReadTimeInMinutes = 8,
                FeaturedImage = new Image() { ImageId = post2Image.Id },
                BlogPostTranslations =
                [
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Designing Luxury: From Sketch to Finished Piece",
                        Excerpt = "How a concept becomes a luxury woodwork piece in our workshop.",
                        Content =
                            "Design starts with a conversation. We sketch, refine, and prototype. Each step includes material selection, scale planning, and iterative feedback until the design harmonizes aesthetics with function."
                    },
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "تصميم الفخامة: من الرسم إلى القطعة النهائية",
                        Excerpt = "كيف يتحول المفهوم إلى قطعة خشبية فاخرة في ورشتنا.",
                        Content =
                            "يبدأ التصميم بالحوار. نقوم بالرسم والتكرار والنمذجة. تتضمن كل خطوة اختيار المواد وتخطيط القياس وردود الفعل حتى يتناغم التصميم بين الجمال والوظيفة."
                    }
                ]
            },
            new BlogPost()
            {
                Author = "Al-Furat Team",
                PublishDate = DateTime.UtcNow.AddDays(-10),
                ReadTimeInMinutes = 10,
                FeaturedImage = new Image() { ImageId = post3Image.Id },
                BlogPostTranslations =
                [
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Choosing the Right Wood for Inlay and Durability",
                        Excerpt = "Tips on wood selection for beautiful and lasting inlay work.",
                        Content =
                            "Wood selection is critical. We consider grain, hardness, and stability. Tropical hardwoods offer color contrast; temperate species provide fine grain. Proper drying and acclimatization prevent warping."
                    },
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "اختيار الخشب المناسب للإدخال والمتانة",
                        Excerpt = "نصائح لاختيار الخشب لعمل الإدخال الجميل والمستدام.",
                        Content =
                            "اختيار الخشب أمر بالغ الأهمية. نأخذ بعين الاعتبار الحبوب والصلابة والثبات. توفر الأخشاب الاستوائية تباينًا لونيًا؛ وتمنح الأنواع المعتدلة حبيبات دقيقة. التجفيف الملائم يمنع الانحناء."
                    }
                ]
            },
            new BlogPost()
            {
                Author = "Al-Furat Team",
                PublishDate = DateTime.UtcNow.AddDays(-3),
                ReadTimeInMinutes = 5,
                FeaturedImage = new Image() { ImageId = post4Image.Id },
                BlogPostTranslations =
                [
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.En,
                        Title = "Finishes & Care: Keeping Your Woodwork Beautiful",
                        Excerpt = "Simple care routines that preserve finish and color.",
                        Content =
                            "A proper finish protects wood and enhances color. We recommend gentle cleaning, avoiding direct sunlight, and periodic oiling or waxing depending on the finish to maintain luster and longevity."
                    },
                    new BlogPostTranslation()
                    {
                        LanguageCode = LanguageCode.Ar,
                        Title = "التشطيبات والعناية: الحفاظ على جمال أعمالكم الخشبية",
                        Excerpt = "روتينات عناية بسيطة تحافظ على الطلاء واللون.",
                        Content =
                            "يحمي الطلاء الجيد الخشب ويبرز لونه. نوصي بالتنظيف بلطف، وتجنب التعرض المباشر للشمس، والتشحيم أو التلميع الدوري وفق نوع الطلاء للحفاظ على اللمعان وطول العمر."
                    }
                ]
            }
        ];

        await context.BlogPosts.AddRangeAsync(blogPosts);
        await context.SaveChangesAsync();
    }

    private static async Task SeedUsers(IServiceScope serviceScope)
    {
        var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var hasher = serviceScope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var admin = new User()
        {
            Username = "Admin"
        };
        admin.PasswordHash = hasher.HashPassword(admin, "123");

        await context.Users.AddAsync(admin);
        await context.SaveChangesAsync();
    }

    public static async Task InitializeAsync(IServiceScope serviceScope)
    {
        await using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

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

        if (context.BlogPosts.Any() == false)
        {
            await SeedBlogPosts(serviceScope);
        }

        if (context.Users.Any() == false)
        {
            await SeedUsers(serviceScope);
        }
    }
}