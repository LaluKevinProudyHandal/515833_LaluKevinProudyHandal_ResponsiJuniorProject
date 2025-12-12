# ? DevTrack - Single File EXE Setup Complete!

## ?? Yang Sudah Dikonfigurasi:

### 1. **Project File (.csproj)** ?
File `ProyekJunproTIF.csproj` sudah dikonfigurasi dengan:
- ? Single-file publishing enabled
- ? Self-contained mode untuk standalone
- ? Windows x64 target
- ? ReadyToRun compilation untuk startup cepat
- ? Native libraries included
- ? File compression enabled

### 2. **Build Scripts** ?
Tersedia 3 cara untuk build:

#### **A. Batch Files (Windows CMD)**
- `publish-standalone.bat` ? EXE standalone (70-100 MB)
- `publish-lightweight.bat` ? EXE kecil (5-10 MB, butuh .NET 8)

#### **B. PowerShell Script (Modern)**
- `Publish-DevTrack.ps1` ? Interactive script dengan progress

#### **C. Manual Command**
- Lihat `QUICK_BUILD_GUIDE.md`

### 3. **Documentation** ?
- `PUBLISH_README.md` ? Panduan lengkap
- `QUICK_BUILD_GUIDE.md` ? Quick reference

---

## ?? Cara Menggunakan (SUPER MUDAH!)

### **Metode Tercepat:**

1. **Double-click** file: `publish-standalone.bat`
2. Tunggu beberapa menit
3. File `DevTrack.exe` akan ada di folder `publish\`
4. **Done!** ??

### **Output:**
```
publish/
??? DevTrack.exe  (Ready to distribute!)
```

---

## ?? Perbandingan Metode

| Metode | File Size | Butuh .NET Runtime? | Waktu Build | Recommended |
|--------|-----------|---------------------|-------------|-------------|
| **Standalone** | 70-100 MB | ? Tidak | ~2-3 menit | ? **Yes** (untuk distribusi) |
| **Lightweight** | 5-10 MB | ? Ya (.NET 8) | ~1 menit | ?? Hanya jika target sudah punya .NET 8 |

---

## ?? Rekomendasi

### **Untuk Distribusi ke User/Client:**
```cmd
publish-standalone.bat
```
**Alasan**: User tidak perlu install apapun, langsung bisa jalan!

### **Untuk Development/Testing:**
```cmd
publish-lightweight.bat
```
**Alasan**: Build cepat, size kecil (Anda sudah punya .NET 8)

---

## ?? Next Steps

### **Setelah Build:**

1. **Test EXE:**
   ```cmd
   cd publish
   DevTrack.exe
   ```

2. **Copy ke PC Lain:**
   - Copy file `DevTrack.exe`
   - Paste ke PC target
   - Double-click untuk run
   - **Pastikan PostgreSQL accessible** (jika database remote)

3. **Distribution:**
   - Zip file `DevTrack.exe`
   - Upload ke Google Drive / OneDrive
   - Share link
   - Atau buat installer dengan Inno Setup

---

## ?? Konfigurasi Connection String

**PENTING**: Jika database di PC berbeda, edit connection string:

### **Lokasi**: `ProyekJunproTIF\Form1.cs` (Line 11)
```csharp
private string connectionString = "Host=localhost;Port=5433;Username=postgres;Password=fufufafa;Database=ResponsiKevin;";
```

### **Ubah menjadi**:
```csharp
// Contoh: Database di server remote
private string connectionString = "Host=192.168.1.100;Port=5433;Username=postgres;Password=fufufafa;Database=ResponsiKevin;";
```

**Rebuild setelah ubah connection string!**

---

## ?? Security Note

?? **Password dalam plain text!**

Untuk production, gunakan salah satu:
1. **Environment Variable**:
   ```csharp
   var password = Environment.GetEnvironmentVariable("DB_PASSWORD");
   ```

2. **App.config / appsettings.json**:
   - Simpan connection string di file config
   - Load saat runtime

3. **User Input**:
   - Buat form login untuk input database credentials
   - Simpan di encrypted local storage

---

## ?? Testing Checklist

- [ ] Build berhasil tanpa error
- [ ] EXE bisa dijalankan di komputer sendiri
- [ ] Test INSERT, UPDATE, DELETE
- [ ] Kalkulasi skor & gaji bekerja
- [ ] DataGridView menampilkan data
- [ ] Test di komputer lain (jika mungkin)
- [ ] Antivirus tidak block EXE

---

## ?? Common Issues & Solutions

### **Issue 1: "App won't start"**
**Solution:**
- Klik kanan EXE ? Properties ? Unblock
- Atau run from Command Prompt untuk lihat error:
  ```cmd
  cd publish
DevTrack.exe
  ```

### **Issue 2: "Database connection failed"**
**Solution:**
- Pastikan PostgreSQL running
- Cek connection string
- Cek firewall rules (port 5433)

### **Issue 3: "Build failed"**
**Solution:**
```cmd
dotnet restore ProyekJunproTIF\ProyekJunproTIF.csproj
dotnet clean ProyekJunproTIF\ProyekJunproTIF.csproj
```
Lalu run build script lagi

### **Issue 4: "File size too large"**
**Solution:**
- Gunakan `publish-lightweight.bat` jika target punya .NET 8
- Atau enable trimming (advanced, bisa cause issues)

---

## ?? Support & Resources

### **Documentation Files:**
- `PUBLISH_README.md` ? Panduan detail
- `QUICK_BUILD_GUIDE.md` ? Quick reference
- `ProyekJunproTIF.csproj` ? Project configuration

### **Scripts:**
- `publish-standalone.bat` ? Windows batch script
- `publish-lightweight.bat` ? Windows batch script
- `Publish-DevTrack.ps1` ? PowerShell script

### **Useful Links:**
- .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
- Npgsql Docs: https://www.npgsql.org/doc/
- Inno Setup: https://jrsoftware.org/isinfo.php

---

## ?? Advanced Options

### **Custom Icon:**
1. Add `DevTrack.ico` to project folder
2. Edit `.csproj`:
   ```xml
   <ApplicationIcon>DevTrack.ico</ApplicationIcon>
   ```

### **Smaller Size (dengan risk):**
```cmd
dotnet publish -p:PublishTrimmed=true
```
?? **Warning**: Bisa cause runtime errors dengan Npgsql!

### **ARM64 Support:**
```cmd
dotnet publish -r win-arm64
```

### **Create Installer:**
Use Inno Setup or WiX Toolset untuk professional installer

---

## ? Summary

Anda sekarang punya:
1. ? Project dikonfigurasi untuk single-file publishing
2. ? Build scripts siap pakai
3. ? Documentation lengkap
4. ? Cara untuk distribusi aplikasi

**Tinggal jalankan** `publish-standalone.bat` dan Anda punya EXE standalone! ??

---

**Author**: LaluKevinProudyHandal  
**Project**: DevTrack - Developer Performance Tracker  
**Version**: 1.0.0  
**Date**: 2024
