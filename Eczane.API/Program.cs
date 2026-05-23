using Eczane.API.Data;
using Eczane.API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVÝS YAPILANDIRMALARI ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", Type = SecuritySchemeType.Http, Scheme = "Bearer", BearerFormat = "JWT", In = ParameterLocation.Header });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });

});
builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();
var app = builder.Build();

app.UseSwagger(); app.UseSwaggerUI(); app.UseHttpsRedirection(); app.UseAuthentication(); app.UseAuthorization();

// --- 2. ÝLAÇ ENDPOINTLERÝ (Hiyerarþik Yetki) ---

// SADECE kendi eczanesinin ilaçlarýný listele
app.MapGet("/api/ilaclar", async (AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value;
    return await db.Ilaclar
        .Where(i => i.EczaneAdi == eczane) // Ýzolasyon burada baþlar
        .Include(i => i.Tedarikci)
        .ToListAsync();
}).RequireAuthorization();

// Kategori Filtresi: Sadece giriþ yapan eczanenin o kategorideki ilaçlarýný getir.
app.MapGet("/api/ilaclar/kategori/{kategori}", async (string kategori, AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value;
    return await db.Ilaclar
        .Where(x => x.Kategori == kategori && x.EczaneAdi == eczane) // Ýzolasyon eklendi
        .ToListAsync();
}).RequireAuthorization();

// Kritik Stok (Filtreli)
app.MapGet("/api/ilaclar/kritik-stok", async (AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value;
    return await db.Ilaclar
        .Where(i => i.EczaneAdi == eczane && i.StokAdedi < 10)
        .ToListAsync();
}).RequireAuthorization(p => p.RequireRole("Admin", "User"));

// Yakýn Tarihli (SKT): Sadece kendi eczanesinin yaklaþan ilaçlarýný gör.
app.MapGet("/api/ilaclar/yakin-tarihli", async (AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value;
    var ucAySonra = DateTime.Now.AddMonths(3);
    return await db.Ilaclar
        .Where(i => i.SonKullanmaTarihi <= ucAySonra && i.SonKullanmaTarihi >= DateTime.Now && i.EczaneAdi == eczane)
        .ToListAsync();
}).RequireAuthorization(p => p.RequireRole("Admin", "User"));

// Ýlaç Ekleme (Eczaneyi otomatik ata)
app.MapPost("/api/ilaclar", async (Ilac yeni, AppDbContext db, ClaimsPrincipal user) => {
    yeni.EczaneAdi = user.FindFirst("EczaneAdi")?.Value; // Kim eklediyse onun eczanesine yaz
    yeni.CreatedAt = DateTime.Now;
    yeni.CreatedBy = user.Identity?.Name;
    db.Ilaclar.Add(yeni);
    await db.SaveChangesAsync();
    return Results.Created($"/api/ilaclar/{yeni.Id}", yeni);
}).RequireAuthorization(p => p.RequireRole("Admin"));

app.MapPut("/api/ilaclar/{id}", async (int id, Ilac guncel, AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value; // 1. Eczaneyi al

    // 2. SADECE kendi eczanesine ait olaný bulabilir
    var ilac = await db.Ilaclar.FirstOrDefaultAsync(i => i.Id == id && i.EczaneAdi == eczane);

    if (ilac is null) return Results.NotFound("Ýlaç bulunamadý veya bu eczaneye ait deðil!");

    // Verileri güncelle
    ilac.Ad = guncel.Ad;
    ilac.Barkod = guncel.Barkod;
    ilac.StokAdedi = guncel.StokAdedi;
    ilac.Fiyat = guncel.Fiyat;
    ilac.Kategori = guncel.Kategori;
    ilac.ReceteliMi = guncel.ReceteliMi;
    ilac.SonKullanmaTarihi = guncel.SonKullanmaTarihi;
    ilac.TedarikciId = guncel.TedarikciId;

    // Audit Log
    ilac.UpdatedAt = DateTime.Now;
    ilac.UpdatedBy = user.Identity?.Name;

    await db.SaveChangesAsync();
    return Results.Ok(ilac);
}).RequireAuthorization(p => p.RequireRole("Admin"));

app.MapDelete("/api/ilaclar/{id}", async (int id, AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value;

    // SADECE kendi eczanesine ait olaný bulup silebilir
    var ilac = await db.Ilaclar.FirstOrDefaultAsync(i => i.Id == id && i.EczaneAdi == eczane);

    if (ilac is null) return Results.NotFound("Ýlaç bulunamadý veya bu eczaneye ait deðil!");

    db.Ilaclar.Remove(ilac);
    await db.SaveChangesAsync();
    return Results.Ok();
}).RequireAuthorization(p => p.RequireRole("Admin"));


// --- 3. TEDARÝKÇÝ ENDPOINTLERÝ (SuperAdmin Yetkisi) ---

app.MapGet("/api/tedarikciler", async (AppDbContext db) => await db.Tedarikciler.ToListAsync()).RequireAuthorization();

// Tedarikçi Ekleme: SADECE SuperAdmin (Ceren) yapabilir.
app.MapPost("/api/tedarikciler", async (Tedarikci yeni, AppDbContext db) => {
    yeni.CreatedAt = DateTime.Now; db.Tedarikciler.Add(yeni); await db.SaveChangesAsync(); return Results.Created($"/api/tedarikciler/{yeni.Id}", yeni);
}).RequireAuthorization(p => p.RequireRole("SuperAdmin"));


// --- 4. SATIÞ ENDPOINTLERÝ (Admin & User Yetkisi - Veri Ýzolasyonlu) ---

// Satýþ Yapma: Sadece kendi eczanesindeki ilacý satabilir.
app.MapPost("/api/satislar", async (Satis satis, AppDbContext db, ClaimsPrincipal user) => {
    // Token içindeki EczaneAdi claim'ini çekiyoruz
    var eczane = user.FindFirst("EczaneAdi")?.Value;

    // ÖNEMLÝ: Ýlacý ararken sadece bu eczaneye ait olup olmadýðýný da kontrol ediyoruz
    var ilac = await db.Ilaclar.FirstOrDefaultAsync(i => i.Id == satis.IlacId && i.EczaneAdi == eczane);

    if (ilac == null) return Results.BadRequest("Ýlaç bu eczaneye ait deðil veya bulunamadý!");
    if (ilac.StokAdedi < satis.Adet) return Results.BadRequest("Stok yetersiz!");

    // Stok düþ ve satýþý eczaneye zimmetle
    ilac.StokAdedi -= satis.Adet;
    satis.EczaneAdi = eczane;
    satis.SatisTarihi = DateTime.Now;
    satis.CreatedAt = DateTime.Now;
    satis.CreatedBy = user.Identity?.Name;
    satis.ToplamFiyat = ilac.Fiyat * satis.Adet;

    db.Satislar.Add(satis);
    await db.SaveChangesAsync();

    return Results.Ok(new { Mesaj = "Satýþ baþarýlý", KalanStok = ilac.StokAdedi });
}).RequireAuthorization(p => p.RequireRole("Admin", "User"));

// Satýþ Geçmiþi: SADECE kendi eczanesinin geçmiþini görür.
app.MapGet("/api/satislar/gecmis", async (AppDbContext db, ClaimsPrincipal user) => {
    var eczane = user.FindFirst("EczaneAdi")?.Value;

    return await db.Satislar
        .Where(s => s.EczaneAdi == eczane) // Baþkasýnýn satýþýný görmesini engeller
        .Include(s => s.Ilac)
        .OrderByDescending(s => s.SatisTarihi)
        .ToListAsync();
}).RequireAuthorization(p => p.RequireRole("Admin", "User"));


// --- 5. KULLANICI, ÞÝFRE VE ONAY (Zýrhlý Hiyerarþi) ---

app.MapPost("/api/kullanicilar/kayit", async (Kullanici yeni, AppDbContext db) => {
    var ilkMi = !await db.Kullanicilar.AnyAsync();
    yeni.Rol = ilkMi ? "SuperAdmin" : yeni.Rol;
    yeni.OnayliMi = ilkMi;
    db.Kullanicilar.Add(yeni);
    await db.SaveChangesAsync();
    return Results.Ok(yeni);
});

// --- 5. KULLANICI GÝRÝÞ (Token'a Eczane Bilgisi Gömüldü) ---
app.MapPost("/api/kullanicilar/giris", async (
    [FromQuery] string kadi,
    [FromQuery] string sifre,
    [FromServices] AppDbContext db,
    [FromServices] IConfiguration config) =>
{
    var user = await db.Kullanicilar.FirstOrDefaultAsync(u => u.KullaniciAdi == kadi && u.Sifre == sifre);

    if (user == null || !user.OnayliMi)
        return Results.BadRequest("Hatalý giriþ veya onay bekleyen hesap.");

    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.ASCII.GetBytes(config["Jwt:Key"]!);

    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.Name, user.KullaniciAdi),
            new Claim(ClaimTypes.Role, user.Rol),
            // ÝZOLASYON ANAHTARI: Eczane adýný Token içine gömüyoruz
            new Claim("EczaneAdi", user.EczaneAdi ?? "")
        }),
        Expires = DateTime.UtcNow.AddDays(7),
        Issuer = config["Jwt:Issuer"],
        Audience = config["Jwt:Audience"],
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);

    return Results.Ok(new
    {
        Token = tokenHandler.WriteToken(token),
        Rol = user.Rol,
        EczaneAdi = user.EczaneAdi
    });
});

// --- YENÝ: ÞÝFRE DEÐÝÞTÝRME ENDPOINT'Ý (Mobil AuthService Ýle %100 Uyumlu) ---
app.MapPut("/api/kullanicilar/sifre-degistir", async (
    [FromQuery] string kadi,
    [FromQuery] string yeniSifre,
    [FromServices] AppDbContext db,
    HttpContext context) =>
{
    // Güvenlik Kontrolü: Giriþ yapan kullanýcý sadece KENDÝ þifresini deðiþtirebilir
    var loginYapanUser = context.User.Identity?.Name;
    if (loginYapanUser != kadi)
    {
        return Results.Json(new { Mesaj = "Baþka bir kullanýcýnýn þifresini deðiþtiremezsiniz!" }, statusCode: 403);
    }

    var user = await db.Kullanicilar.FirstOrDefaultAsync(u => u.KullaniciAdi == kadi);
    if (user == null) return Results.NotFound("Kullanýcý bulunamadý.");

    // Þifreyi güncelle ve kaydet
    user.Sifre = yeniSifre;
    await db.SaveChangesAsync();

    return Results.Ok(new { Mesaj = "Þifreniz baþarýyla güncellendi." });

}).RequireAuthorization(); // Token zorunluluðu eklendi

// --- ONAY LÝSTESÝ (Kalfanýn Eczane Seçmediði Senaryoya Göre Güncellendi) ---
// --- ONAY LÝSTESÝ (Kusursuzlaþtýrýlmýþ Sürüm) ---
app.MapGet("/api/kullanicilar/onay-listesi", async (
    [FromServices] AppDbContext db,
    HttpContext context) =>
{
    var rol = context.User.FindFirst(ClaimTypes.Role)?.Value;

    if (rol == "SuperAdmin")
    {
        var adminler = await db.Kullanicilar.Where(u => !u.OnayliMi && u.Rol == "Admin").ToListAsync();
        return Results.Ok(adminler ?? new List<Kullanici>());
    }

    if (rol == "Admin")
    {
        // Onaylanmamýþ kalfalarý getir, eðer hiç yoksa boþ liste dön (null dönüp uygulamayý patlatmasýn)
        var kalfalar = await db.Kullanicilar.Where(u => !u.OnayliMi && u.Rol == "User").ToListAsync();
        return Results.Ok(kalfalar ?? new List<Kullanici>());
    }

    return Results.Forbid();
}).RequireAuthorization(p => p.RequireRole("SuperAdmin", "Admin"));

// --- ONAYLAMA (Eczane Atamasý Gerçekleþen Kýsým) ---
app.MapPut("/api/kullanicilar/onayla/{id}", async (
    [FromRoute] int id,
    [FromServices] AppDbContext db,
    HttpContext context) =>
{
    var loginYapanKullaniciAdi = context.User.Identity?.Name;
    var loginYapanRol = context.User.FindFirst(ClaimTypes.Role)?.Value;

    var admin = await db.Kullanicilar.FirstOrDefaultAsync(u => u.KullaniciAdi == loginYapanKullaniciAdi);
    var hedef = await db.Kullanicilar.FindAsync(id);

    if (hedef == null || admin == null) return Results.NotFound();

    if (loginYapanRol == "Admin")
    {
        if (hedef.Rol != "User") return Results.Json(new { Mesaj = "Eczacý sadece kalfa onaylayabilir!" }, statusCode: 403);

        // Kalfa onaylandýðý an, onu onaylayan Eczacýnýn sahip olduðu eczane adýna resmen baðlanýr.
        hedef.EczaneAdi = admin.EczaneAdi;
    }
    else if (loginYapanRol == "SuperAdmin")
    {
        if (hedef.Rol != "Admin") return Results.Json(new { Mesaj = "SuperAdmin sadece eczacý onaylar!" }, statusCode: 403);
    }

    hedef.OnayliMi = true;
    await db.SaveChangesAsync();
    return Results.Ok(new { Mesaj = $"{hedef.KullaniciAdi} baþarýyla onaylandý." });

}).RequireAuthorization(p => p.RequireRole("SuperAdmin", "Admin"));

app.Run();