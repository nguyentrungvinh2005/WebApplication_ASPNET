using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WebApplication_ASPNET.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Lấy chuỗi kết nối từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Đổi sang dùng SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddAuthorization();

// 3. Cấu hình Identity để sử dụng Roles
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddRoles<IdentityRole>() // <-- Thêm dòng này để kích hoạt Roles
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- BẮT ĐẦU PHẦN CẤU HÌNH POLICY ---
builder.Services.AddAuthorization(options =>
{
    // 1. Chính sách chỉ dành cho Admin
    // Đặt tên policy là "AdminOnly"
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole("Admin");
    });

    // 2. Chính sách cho cả Admin và User
    // Đặt tên policy là "UserAccess"
    options.AddPolicy("UserAccess", policy =>
    {
        // Yêu cầu có 1 trong 2 role này
        policy.RequireRole("Admin", "User");
    });

    // có thể dùng RequireAssertion để làm logic phức tạp hơn
    // options.AddPolicy("UserAccess", policy =>
    //    policy.RequireAssertion(context =>
    //        context.User.IsInRole("Admin") || context.User.IsInRole("User")));
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo()
    {
        Title = "Auth Demo",
        Version = "v1"
    });
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
    {
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Please enter a token",
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


var app = builder.Build();

app.MapIdentityApi<IdentityUser>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//// 4. Tự động tạo Roles và Users khi ứng dụng chạy (Seed Data)
////    Chúng ta bọc trong using (var scope...) để lấy các services
//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    try
//    {
//        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
//        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
//        await SeedDatabase(userManager, roleManager);
//    }
//    catch (Exception ex)
//    {
//        var logger = services.GetRequiredService<ILogger<Program>>();
//        logger.LogError(ex, "An error occurred seeding the DB.");
//    }
//}

app.Run();


//// 5. Hàm helper để seed data
//async Task SeedDatabase(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
//{
//    // Tạo các Roles
//    string[] roleNames = { "Admin", "User" };
//    foreach (var roleName in roleNames)
//    {
//        var roleExist = await roleManager.RoleExistsAsync(roleName);
//        if (!roleExist)
//        {
//            // tạo role mới
//            await roleManager.CreateAsync(new IdentityRole(roleName));
//        }
//    }

//    // Tạo Admin User
//    var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
//    if (adminUser == null)
//    {
//        adminUser = new IdentityUser()
//        {
//            UserName = "admin@gmail.com",
//            Email = "admin@gmail.com",
//            EmailConfirmed = true // Xác thực email luôn
//        };
//        // Mật khẩu là "Admin@123"
//        var result = await userManager.CreateAsync(adminUser, "Admin@123");
//        if (result.Succeeded)
//        {
//            await userManager.AddToRoleAsync(adminUser, "Admin");
//        }
//    }

//    // Tạo Normal User
//    var normalUser = await userManager.FindByEmailAsync("user@gmail.com");
//    if (normalUser == null)
//    {
//        normalUser = new IdentityUser()
//        {
//            UserName = "user@gmail.com",
//            Email = "user@gmail.com",
//            EmailConfirmed = true
//        };
//        // Mật khẩu là "User@123"
//        var result = await userManager.CreateAsync(normalUser, "User@123");
//        if (result.Succeeded)
//        {
//            await userManager.AddToRoleAsync(normalUser, "User");
//        }
//    }
//}