# SimpleServiceASMX

Contoh sederhana layanan web SOAP (ASMX) berbasis ASP.NET (.NET Framework 4.7.2) untuk mengelola data perangkat (device) dengan penyimpanan **PostgreSQL**. Proyek ini dibuat sebagai media belajar struktur layanan sederhana dengan pemisahan lapisan **Endpoint → Service → Repository → Model**.

## Deskripsi

`SimpleServiceASMX` menyediakan tiga operasi web service:

| Method | Signature | Keterangan |
|--------|-----------|------------|
| `GetDevices` | `Devices[] GetDevices()` | Mengambil semua data perangkat dari database. |
| `GetDeviceById` | `Devices GetDeviceById(string id)` | Mengambil satu perangkat berdasarkan `id`. Mengembalikan `null` jika tidak ditemukan atau `id` kosong. |
| `AddDevice` | `Devices AddDevice(Devices device)` | Menyimpan perangkat baru ke database. Mengembalikan data yang tersimpan, atau `null` jika ada field kosong atau `id` sudah ada (duplikat). |

Data disimpan di tabel PostgreSQL `devices`. Data awal (`DEV001`, `DEV002`) tersedia di `SimpleServiceASMX/db/init.sql`.

## Teknologi

- ASP.NET Web Services (ASMX) — SOAP 1.1 / 1.2
- .NET Framework 4.7.2
- C#
- PostgreSQL 12+ dan **Npgsql 4.1.12** (ADO.NET)
- IIS Express (development)
- NuGet: `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` 2.0.1, `Npgsql` 4.1.12 beserta dependensinya (`System.Memory`, `System.Buffers`, `System.Text.Json`, dll.)

## Prasyarat

- Windows dengan Visual Studio 2019/2022 (workload **ASP.NET and web development**), atau minimal **MSBuild** (dari Visual Studio Build Tools) + **IIS Express**
- .NET Framework 4.7.2 Developer Pack
- **PostgreSQL** berjalan (default `localhost:5432`) dan tersedia `psql` atau pgAdmin
- Koneksi internet saat pertama kali melakukan restore NuGet (opsional, paket sudah tersedia di folder `packages`)

## Instalasi & Menjalankan

1. Clone / salin repository ini.

2. Siapkan database PostgreSQL. Buat database lalu jalankan skrip inisialisasi (dari folder root repo):

   ```powershell
   psql -U postgres -c "CREATE DATABASE simpleservice;"
   psql -U postgres -d simpleservice -f SimpleServiceASMX\db\init.sql
   ```

   Skrip tersebut membuat tabel `devices` dan mengisi data awal (`ON CONFLICT (id) DO NOTHING`, aman dijalankan berulang).

3. Sesuaikan connection string di `SimpleServiceASMX\Web.config` dengan kredensial PostgreSQL Anda:

   ```xml
   <connectionStrings>
     <add name="DeviceDb"
          connectionString="Host=localhost;Port=5432;Database=simpleservice;Username=postgres;Password=postgres"
          providerName="Npgsql" />
   </connectionStrings>
   ```

   > Jangan commit kredensial database yang asli ke repository.

4. Restore paket NuGet bila folder `packages` belum lengkap:

   ```powershell
   nuget restore SimpleServiceASMX.sln
   ```

5. Jalankan dengan salah satu opsi berikut.

### Opsi A — Visual Studio

1. Buka `SimpleServiceASMX.sln` di Visual Studio.
2. Build solution (`Ctrl+Shift+B`).
3. Jalankan proyek `SimpleServiceASMX` dengan **F5** atau `Ctrl+F5`. Visual Studio akan menjalankan IIS Express pada:

   ```text
   https://localhost:44356/SimpleServiceASMX.asmx
   ```

   Port dapat berubah; cek URL pada jendela browser yang terbuka.

### Opsi B — VS Code

Proyek ini memakai .NET Framework (`.csproj` gaya lama), jadi build dan run dilakukan lewat **MSBuild** dan **IIS Express** dari terminal (bukan `dotnet run`).

1. Install ekstensi VS Code **C#** (Microsoft). Jika diminta, install juga .NET SDK untuk kebutuhan ekstensi; proyek tetap di-build dengan MSBuild/.NET Framework.
2. Buka folder root `SimpleServiceASMX` di VS Code (`File → Open Folder`).
3. Buka **Developer PowerShell for VS** (atau terminal yang `MSBuild` dan `nuget` sudah ada di PATH), lalu arahkan ke folder proyek. Jika memakai terminal PowerShell biasa, panggil MSBuild dengan path lengkap:

   ```powershell
   & "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" SimpleServiceASMX.sln /p:Configuration=Debug
   ```

   Path MSBuild dapat berbeda tergantung edisi Visual Studio yang terpasang (Professional/Enterprise/BuildTools).

4. Jalankan IIS Express langsung dari terminal. `/path` harus mengarah ke folder proyek `SimpleServiceASMX` (folder yang berisi `Web.config` dan `SimpleServiceASMX.asmx`), bukan folder root solution:

   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"<lokasi-repo>\SimpleServiceASMX\SimpleServiceASMX" /port:51313
   ```

   Ganti `51313` bila port tersebut sedang dipakai. Biarkan terminal tetap terbuka selama service berjalan; hentikan dengan `Ctrl+C`.

5. Buka di browser:

   ```text
   http://localhost:51313/SimpleServiceASMX.asmx
   ```

   Port `44356` pada `.csproj` adalah konfigurasi SSL IIS Express milik Visual Studio; untuk VS Code cukup gunakan HTTP di port `51313` (atau sesuaikan sendiri bila membutuhkan HTTPS).

6. (Opsional) Debug di VS Code: jalankan IIS Express di terminal, lalu tambahkan `.vscode/launch.json`:

   ```json
   {
     "version": "0.2.0",
     "configurations": [
       {
         "name": "Attach to IIS Express",
         "type": "clr",
         "request": "attach",
         "processId": "${command:pickProcess}"
       }
     ]
   }
   ```

   Tekan `F5`, pilih proses `iisexpress.exe`, lalu pasang breakpoint di file `.cs`.

### Verifikasi

Halaman help ASMX akan menampilkan daftar operasi. Link **WSDL** tersedia di:

```text
http://localhost:51313/SimpleServiceASMX.asmx?WSDL
```

(Saat dijalankan lewat Visual Studio, gunakan `https://localhost:44356/SimpleServiceASMX.asmx?WSDL`.)

Cek juga data di database:

```powershell
psql -U postgres -d simpleservice -c "SELECT * FROM devices ORDER BY id;"
```

### Pengujian

Ganti host/port sesuai cara menjalankan (`44356` untuk Visual Studio dengan HTTPS, `51313` untuk IIS Express manual/VS Code dengan HTTP).

#### HTTP GET (method berparameter primitif)

`GetDevices` dan `GetDeviceById` bisa diuji langsung dari browser:

```text
https://localhost:44356/SimpleServiceASMX.asmx/GetDevices
https://localhost:44356/SimpleServiceASMX.asmx/GetDeviceById?id=DEV001
```

#### SOAP 1.1 — `GetDeviceById`

```xml
POST /SimpleServiceASMX.asmx HTTP/1.1
Host: localhost
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://tempuri.org/GetDeviceById"

<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <GetDeviceById xmlns="http://tempuri.org/">
      <id>DEV001</id>
    </GetDeviceById>
  </soap:Body>
</soap:Envelope>
```

Contoh respons (potongan):

```xml
<Devices id="DEV001" type="gateway">
  <name>Raspberry Pi 4</name>
  <protocol>MQTT</protocol>
  <status>active</status>
</Devices>
```

#### SOAP 1.1 — `AddDevice`

`AddDevice` memakai parameter objek `Devices`, sehingga **test form bawaan browser tidak tersedia** (hanya mendukung parameter primitif). Gunakan Postman/SoapUI (impor `?WSDL`) atau kirim SOAP request berikut:

```xml
POST /SimpleServiceASMX.asmx HTTP/1.1
Host: localhost
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://tempuri.org/AddDevice"

<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <AddDevice xmlns="http://tempuri.org/">
      <device id="ID-UNIK" type="tipe-device">
        <name>Nama Device</name>
        <protocol>MQTT</protocol>
        <status>active</status>
      </device>
    </AddDevice>
  </soap:Body>
</soap:Envelope>
```

Respons sukses:

```xml
<AddDeviceResponse xmlns="http://tempuri.org/">
  <AddDeviceResult id="ID-UNIK" type="tipe-device">
    <name>Nama Device</name>
    <protocol>MQTT</protocol>
    <status>active</status>
  </AddDeviceResult>
</AddDeviceResponse>
```

Jika `id` sudah ada (duplikat) atau ada field kosong, method mengembalikan `null`:

```xml
<AddDeviceResponse xmlns="http://tempuri.org/" />
```

Contoh pengujian dari PowerShell (disarankan, karena `curl.exe` di PowerShell 5.1 dapat membuang tanda kutip pada header `SOAPAction` sehingga server membalas `400 Bad Request`):

```powershell
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }

# Ganti nilai berikut sesuai kebutuhan (id harus unik)
$id       = "ID-UNIK"
$type     = "tipe-device"
$name     = "Nama Device"
$protocol = "MQTT"
$status   = "active"

$body = @"
<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <AddDevice xmlns="http://tempuri.org/">
      <device id="$id" type="$type">
        <name>$name</name>
        <protocol>$protocol</protocol>
        <status>$status</status>
      </device>
    </AddDevice>
  </soap:Body>
</soap:Envelope>
"@

Invoke-WebRequest -Uri "https://localhost:44356/SimpleServiceASMX.asmx" `
  -Method Post -ContentType "text/xml; charset=utf-8" `
  -Headers @{ SOAPAction = '"http://tempuri.org/AddDevice"' } `
  -Body $body -UseBasicParsing | Select-Object -ExpandProperty Content
```

> Catatan: atribut XML (`id`, `type`) dan elemen XML (`name`, `protocol`, `status`) diatur lewat anotasi `[XmlAttribute]` dan `[XmlElement]` pada model `Devices`. Pastikan `id` dan `type` dikirim sebagai **atribut** pada elemen `<device>`, bukan elemen terpisah.

## Alur Workflow

### 1. Alur request

```text
Client (SOAP / HTTP)
        │
        ▼
SimpleServiceASMX.asmx
  → SimpleServiceASMX.asmx.cs  (DeviceServiceEndpoint : WebService)
        │  memanggil method pada service
        ▼
Services/DeviceService.cs
  → validasi input & logika bisnis
        │  memanggil repository
        ▼
Repositories/DeviceRepository.cs
  → akses data PostgreSQL via Npgsql (ADO.NET)
        │  mengembalikan model
        ▼
Model/Devices.cs
        │
        ▼
Response diserialisasi menjadi XML/SOAP ke client
```

### 2. Detail per lapisan

1. **Endpoint (`SimpleServiceASMX.asmx` + `.asmx.cs`)**
   - File `.asmx` berisi direktif yang menghubungkan ke class `SimpleServiceASMX.DeviceServiceEndpoint`.
   - Class tersebut mewarisi `System.Web.Services.WebService` dan menandai method publik dengan `[WebMethod]` agar diekspos sebagai operasi SOAP (`GetDevices`, `GetDeviceById`, `AddDevice`).
   - Endpoint mendelegasikan pekerjaan ke `DeviceService`.

2. **Service (`Services/DeviceService.cs`)**
   - Jembatan antara endpoint dan repository.
   - `GetAllDevices()` meneruskan permintaan ke repository.
   - `GetDeviceById(id)` melakukan validasi `string.IsNullOrWhiteSpace(id)` sebelum memanggil repository.
   - `AddDevices(device)` memvalidasi semua field wajib (`Id`, `Type`, `Name`, `Protocol`, `Status`) tidak kosong, melakukan `Trim()`, lalu memanggil repository. Mengembalikan `null` jika validasi gagal.

3. **Repository (`Repositories/DeviceRepository.cs`)**
   - Membaca connection string `DeviceDb` dari `Web.config` (`ConfigurationManager.ConnectionStrings`).
   - Menggunakan `NpgsqlConnection` + `NpgsqlCommand` dengan query terparameterisasi (`@id`, `@type`, `@name`, `@protocol`, `@status`).
   - `GetAll()` → `SELECT ... FROM devices ORDER BY id`.
   - `GetById(id)` → `SELECT ... FROM devices WHERE id = @id`.
   - `Add(device)` → `INSERT INTO devices ...`; jika terjadi pelanggaran primary key (`PostgresException` dengan `SqlState = "23505"`), mengembalikan `null`.

4. **Model (`Model/Devices.cs`)**
   - POCO `Devices` dengan properti `Id`, `Type`, `Name`, `Protocol`, `Status`.
   - Anotasi `XmlAttribute` / `XmlElement` menentukan bentuk XML hasil serialisasi.

### 3. Data awal (seed)

Disisipkan oleh `SimpleServiceASMX/db/init.sql`:

| Id | Type | Name | Protocol | Status |
|----|------|------|----------|--------|
| `DEV001` | `gateway` | Raspberry Pi 4 | MQTT | active |
| `DEV002` | `industrial-gateway` | Siemens IOT2050 | MQTT | active |

## Struktur Kode

```text
SimpleServiceASMX/
├── SimpleServiceASMX.sln
├── README.md
├── packages/
│   ├── Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.1/
│   └── Npgsql.4.1.12/ + dependensi
└── SimpleServiceASMX/
    ├── SimpleServiceASMX.asmx            # Entry point ASMX (direktif + class endpoint)
    ├── SimpleServiceASMX.asmx.cs         # Class DeviceServiceEndpoint & WebMethod
    ├── Web.config                        # Konfigurasi aplikasi, connection string DeviceDb, binding redirect
    ├── SimpleServiceASMX.csproj          # Konfigurasi proyek (target .NET 4.7.2, IIS Express)
    ├── packages.config                   # Daftar dependensi NuGet
    ├── db/
    │   └── init.sql                      # DDL tabel devices + seed data awal
    ├── Model/
    │   └── Devices.cs                    # Model/POCO + anotasi XML
    ├── Repositories/
    │   └── DeviceRepository.cs           # Akses data PostgreSQL via Npgsql
    ├── Services/
    │   └── DeviceService.cs              # Logika bisnis / validasi / orkestrasi
    ├── Properties/
    │   └── AssemblyInfo.cs               # Metadata assembly
    └── bin/                              # Hasil build
```

## Catatan

- Namespace `Models` untuk class `Devices` berada di folder `Model` — keduanya sengaja dipertahankan sesuai kode yang ada.
- Kredensial database di `Web.config` sebaiknya tidak di-commit dalam kondisi asli; gunakan placeholder atau transform konfigurasi (`Web.Debug.config` / `Web.Release.config`).
- `AddDevice` memakai `id` dari client (bukan auto-generate); `id` duplikat ditolak dan mengembalikan `null`.
- WS-Security dan autentikasi belum disertakan; proyek ini fokus pada contoh alur dasar ASMX dengan database PostgreSQL.
