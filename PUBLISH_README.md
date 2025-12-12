# ?? DevTrack - Single File Executable Guide

## ?? Cara Membuat Single File EXE

Ada **2 metode** untuk membuat executable:

---

## ? **METODE 1: Standalone EXE (Recommended)**

### Kelebihan:
- ? Tidak perlu install .NET Runtime di komputer target
- ? Bisa langsung dijalankan di Windows 10/11
- ? Semua dependency included

### Kekurangan:
- ? File size lebih besar (~70-100 MB)

### Cara Build:

#### **Option A: Menggunakan Batch File (Termudah)**
1. Double-click file: `publish-standalone.bat`
2. Tunggu proses selesai
3. File akan ada di folder: `publish\DevTrack.exe`

#### **Option B: Manual via Command Line**
```bash
dotnet publish ProyekJunproTIF\ProyekJunproTIF.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishReadyToRun=true -o publish
```

---

## ?? **METODE 2: Lightweight EXE**

### Kelebihan:
- ? File size sangat kecil (~5-10 MB)
- ? Build lebih cepat

### Kekurangan:
- ? **BUTUH .NET 8 Runtime** di komputer target
- ? User harus install .NET 8 terlebih dahulu

### Cara Build:

#### **Option A: Menggunakan Batch File**
1. Double-click file: `publish-lightweight.bat`
2. Tunggu proses selesai
3. File akan ada di folder: `publish-lightweight\DevTrack.exe`

#### **Option B: Manual via Command Line**
```bash
dotnet publish ProyekJunproTIF\ProyekJunproTIF.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish-lightweight
```

---

## ?? **METODE 3: Via Visual Studio (GUI)**

### Step-by-step:

1. **Klik kanan** pada project `ProyekJunproTIF` di Solution Explorer
2. Pilih **Publish...**
3. Klik **Add a publish profile**
4. Pilih **Folder** ? Klik **Next**
5. Set output folder: `bin\Release\net8.0-windows\publish\` ? Klik **Finish**
6. Pada profile settings:
   - **Configuration**: Release
   - **Target Framework**: net8.0-windows
   - **Target Runtime**: win-x64
   - **Deployment mode**: Self-contained
   - **Produce single file**: ? (Centang)
   - **Enable ReadyToRun compilation**: ? (Centang)
7. Klik **Publish**

---

## ?? **Requirements untuk Target PC**

### Metode 1 (Standalone):
- Windows 10 version 1607 atau lebih baru
- Windows 11 (semua versi)
- **TIDAK PERLU** install .NET Runtime

### Metode 2 (Lightweight):
- Windows 10 version 1607 atau lebih baru
- Windows 11 (semua versi)
- **WAJIB** install [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## ??? **Output File Structure**

### Metode 1 (Standalone):
```
publish/
??? DevTrack.exe  (70-100 MB, all-in-one)
```

### Metode 2 (Lightweight):
```
publish-lightweight/
??? DevTrack.exe  (5-10 MB, needs runtime)
```

---

## ?? **Configuration Details**

File `.csproj` sudah dikonfigurasi dengan:

```xml
<PublishSingleFile>true</PublishSingleFile>
<SelfContained>true</SelfContained>
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
<PublishReadyToRun>true</PublishReadyToRun>
<PublishTrimmed>false</PublishTrimmed>
<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>
<EnableCompressionInSingleFile>true</EnableCompressionInSingleFile>
```

**Penjelasan:**
- `PublishSingleFile`: Semua file digabung jadi 1 EXE
- `SelfContained`: Include .NET runtime dalam EXE
- `RuntimeIdentifier`: Target Windows 64-bit
- `PublishReadyToRun`: Optimasi startup time
- `IncludeNativeLibrariesForSelfExtract`: Include Npgsql native libraries
- `EnableCompressionInSingleFile`: Kompres untuk size lebih kecil

---

## ?? **Testing EXE**

Setelah build:

1. Copy file `DevTrack.exe` ke folder lain (simulasi PC berbeda)
2. Double-click `DevTrack.exe`
3. Aplikasi harus langsung jalan

**IMPORTANT**: Pastikan PostgreSQL tetap berjalan di `localhost:5433` dengan database `ResponsiKevin`

---

## ?? **Troubleshooting**

### Error: "The application to execute does not exist"
- Pastikan publish berhasil
- Cek folder output

### Error: "Missing .NET Runtime"
- Install .NET 8 Runtime (untuk Metode 2)
- Atau gunakan Metode 1 (Standalone)

### Error: Database Connection Failed
- Pastikan PostgreSQL running
- Cek connection string di `Form1.cs`
- Default: `Host=localhost;Port=5433;Username=postgres;Password=fufufafa;Database=ResponsiKevin;`

### File Size Terlalu Besar
- Gunakan Metode 2 (Lightweight) jika target PC sudah install .NET 8
- Atau enable `PublishTrimmed` (tapi bisa cause runtime issues dengan Npgsql)

---

## ?? **Size Comparison**

| Method | File Size | Requires .NET Runtime | Recommended For |
|--------|-----------|----------------------|-----------------|
| Standalone | ~70-100 MB | ? No | Distribution ke banyak PC |
| Lightweight | ~5-10 MB | ? Yes | Personal use, dev team |

---

## ?? **Distribution Checklist**

Saat mendistribusikan aplikasi:

- [ ] Build EXE dengan salah satu metode di atas
- [ ] Test EXE di komputer lain
- [ ] Sertakan instruksi instalasi PostgreSQL (jika perlu)
- [ ] Dokumentasikan connection string yang perlu diubah
- [ ] Include database schema (SQL script)
- [ ] (Optional) Buat installer dengan Inno Setup atau NSIS

---

## ?? **Advanced: Custom Icon**

Untuk menambahkan icon custom:

1. Buat/download file `.ico` (misalnya `DevTrack.ico`)
2. Copy ke folder project
3. Edit `.csproj`, tambahkan:
```xml
<PropertyGroup>
  <ApplicationIcon>DevTrack.ico</ApplicationIcon>
</PropertyGroup>
```
4. Rebuild

---

## ?? **Creating Installer (Optional)**

Untuk membuat installer professional:

### Using Inno Setup:
1. Download [Inno Setup](https://jrsoftware.org/isinfo.php)
2. Buat script `.iss` untuk include EXE + PostgreSQL setup
3. Compile menjadi `DevTrack_Setup.exe`

### Using ClickOnce:
1. Visual Studio ? Publish
2. Pilih deployment mode: ClickOnce
3. Setup auto-update functionality

---

## ?? **Security Notes**

?? **PENTING**: 
- Connection string berisi password dalam plain text
- Untuk production, gunakan:
  - Environment variables
  - Encrypted config files
  - Azure Key Vault / AWS Secrets Manager

---

## ?? **Support**

Jika ada masalah:
1. Cek file logs di folder aplikasi
2. Run dari Command Prompt untuk lihat error messages
3. Pastikan antivirus tidak block EXE

---

**Author**: LaluKevinProudyHandal  
**Version**: 1.0.0  
**Last Updated**: 2024
