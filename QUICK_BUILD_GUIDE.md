# ?? Quick Reference - Build Single EXE

## ?? Pilihan Metode

### 1?? **Batch File (Windows - Termudah)**
```cmd
# Standalone (70-100 MB, no .NET needed)
publish-standalone.bat

# Lightweight (5-10 MB, needs .NET 8)
publish-lightweight.bat
```

### 2?? **PowerShell (Modern)**
```powershell
# Standalone
.\Publish-DevTrack.ps1 -Mode standalone

# Lightweight
.\Publish-DevTrack.ps1 -Mode lightweight
```

### 3?? **Command Line Manual**
```bash
# Standalone (Recommended)
dotnet publish ProyekJunproTIF\ProyekJunproTIF.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:PublishReadyToRun=true `
  -o publish

# Lightweight (Small size)
dotnet publish ProyekJunproTIF\ProyekJunproTIF.csproj `
  -c Release `
  -r win-x64 `
  --self-contained false `
  -p:PublishSingleFile=true `
  -o publish-lightweight
```

### 4?? **Visual Studio GUI**
1. Klik kanan project ? **Publish**
2. Add profile ? **Folder**
3. Set options:
   - Target Runtime: **win-x64**
   - Deployment mode: **Self-contained**
   - Produce single file: **?**
4. Click **Publish**

---

## ?? Output Location

| Method | Output Folder | EXE Name | Size |
|--------|---------------|----------|------|
| Standalone | `publish\` | `DevTrack.exe` | ~70-100 MB |
| Lightweight | `publish-lightweight\` | `DevTrack.exe` | ~5-10 MB |

---

## ? Quick Test

```cmd
# Navigate to output folder
cd publish

# Run executable
DevTrack.exe
```

---

## ?? Troubleshooting

| Issue | Solution |
|-------|----------|
| "dotnet command not found" | Install .NET 8 SDK |
| Build fails | Run `dotnet restore` first |
| EXE won't start | Check antivirus / Windows Defender |
| Database error | Ensure PostgreSQL running on port 5433 |

---

## ?? Distribution Checklist

- [ ] Build completed successfully
- [ ] Test EXE on another PC
- [ ] Document connection string
- [ ] Include SQL setup script
- [ ] (Optional) Create installer

---

## ?? Recommendation

**For Distribution**: Use **Standalone** (publish-standalone.bat)
**For Development**: Use **Lightweight** (publish-lightweight.bat)

---

**Need help?** Check `PUBLISH_README.md` for detailed guide
