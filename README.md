# Student Management System

Қазақ тіліндегі студенттерді басқару веб-қосымшасы. Технологиялар: ASP.NET Core MVC / .NET 8, Entity Framework Core 8, SQLite, Bootstrap 5.

## Мүмкіндіктер

- Dashboard: студенттер саны, мамандықтар статистикасы, соңғы профильдер.
- Студенттерді қосу, көру, өңдеу, жою.
- Аты, тегі және мамандығы бойынша серверлік іздеу (`searchString`).
- Бір бетте 5 студенттен көрсететін серверлік пагинация.
- JPG/JPEG/PNG профиль суреттері: MIME, кеңейтім, сигнатура, өлшем (2 MiB шегі) тексеріледі; сақтау атауы GUID арқылы жасалады.
- Алғашқы іске қосуда миграция орындалып, 15 мысал студент енгізіледі.

## Жоба құрылымы

```text
Controllers/       MVC контроллерлері
Data/              EF Core контексті және бастапқы деректер
Migrations/        SQLite миграциясы және model snapshot
Models/            Student моделі
Services/          Профиль суретін тексеру/сақтау
ViewModels/        MVC формалары және бет модельдері
Views/             Razor беттері
wwwroot/css/       Интерфейс стильдері
wwwroot/js/        Клиенттік код
wwwroot/uploads/   Жүктелген суреттер (орындалатын файлдар емес)
```

## Талаптар және конфигурация

- .NET SDK 8.0 немесе кейінгі нұсқа; жоба `net8.0` үшін құрастырылады.
- EF Core SQLite және Design пакеттері бір нұсқада (`8.0.34`).
- `UseAppHost=false`, `SelfContained=false`: framework-dependent build, жеке apphost `.exe` файлы жасалмайды. Windows жүйесінде .NET 8 Runtime қажет.
- Жергілікті HTTP профайл: `http://localhost:5240`. HTTPS профайл: `https://localhost:7240`.
- Дерекқор қосылымы `appsettings.json` ішіндегі `DefaultConnection` арқылы беріледі; әдепкі SQLite файлы — жобаның жұмыс бумасындағы `students.db`.
- `Program.cs` әзірлеу ортасында HTTPS-ке күштеп бағыттамайды. Өндірісте HSTS және HTTPS redirection қосылады; production HTTPS endpoint hosting жағында орнатылуы керек.

## VS Code арқылы іске қосу (PowerShell)

Жоба бумасында:

```powershell
dotnet --list-sdks
dotnet restore
dotnet build --configuration Debug --no-restore
dotnet build --configuration Release --no-restore
dotnet run --configuration Debug --launch-profile http
```

Сервер іске қосылғаннан кейін `http://localhost:5240` ашыңыз. VS Code-тың C# Dev Kit іске қосу конфигурациясынан `http` не `https` профайлын таңдауға болады. Бірінші іске қосу дерекқор миграциясын және seed деректерін жасайды.

### HTTPS әзірлеу сертификаты

Сертификатты тексеру:

```powershell
dotnet dev-certs https --check
```

`https` профайлын жергілікті браузерде сенімді ету қажет болса, .NET әзірлеу сертификатын пайдаланушының келісімімен орнатыңыз:

```powershell
dotnet dev-certs https --trust
dotnet run --configuration Debug --launch-profile https
```

Бұл тек `localhost`-тағы әзірлеу сертификаты; ол Code Integrity үшін кодқа қол қою сертификаты емес.

### Порт бос болмаса

Порттың қолданылып тұрғанын тексеру:

```powershell
Get-NetTCPConnection -LocalPort 5240 -State Listen -ErrorAction SilentlyContinue
```

Бос басқа портпен іске қосу (осы іске қосуға арналған):

```powershell
dotnet run --no-launch-profile -- --urls http://localhost:5241
```

Содан соң `http://localhost:5241` ашыңыз. Портты ауыстыру Windows Code Integrity бұғаттауын шешпейді.

## Windows Smart App Control / Code Integrity бұғаттауы

Жобадағы Code Integrity журналында `dotnet.exe` жүктемек болған `тапсырма 6.exe` және `.dll` файлдарына сенім деңгейі жеткіліксіз деген оқиғалар тіркелген. Нақты жоба үшін:

- Оқиғалар: `3077` және `3033`
- Policy ID: `0283ac0f-fff1-49ae-ada1-8a933130cad6`
- Журнал: Event Viewer → Applications and Services Logs → Microsoft → Windows → CodeIntegrity → Operational

Әкімшіге арналған тексеру командасы:

```powershell
Get-WinEvent -FilterHashtable @{
    LogName = 'Microsoft-Windows-CodeIntegrity/Operational'
    Id = 3077, 3033
    StartTime = (Get-Date).AddDays(-1)
} -MaxEvents 10 | Format-List TimeCreated, Id, Message
```

Егер .NET жүктейтін қосымшаны саясат бұғаттаса, сервер басталмайды және браузер `ERR_CONNECTION_REFUSED` көрсетеді. Бұл портқа не MVC-ге қатысты runtime қатесі емес. DLL-ді тікелей `dotnet` арқылы іске қосу да сол DLL-ді жүктеуді талап етеді; apphost-ты алып тастау саясаттан айналып өтпейді және қолтаңба талабын өзгертпейді.

**Әкімшіге ұсынылатын әрекет:** осы оқиға ID мен хабарламаны IT/қауіпсіздік әкімшісіне беріп, ұйым бекіткен даму ортасын немесе ресми қол қойылған build-ті қолдану жөнінде сұраңыз. Егер ұйымыңыз кодқа қол қоюды талап етсе, IT бекіткен ресми code-signing сертификатын және бекітілген қол қою pipeline-ын пайдаланыңыз. Жеке кілтті репозиторийге қоспаңыз; self-signed сертификат Smart App Control оны сенімді деп таниды деген кепіл емес. Windows Defender, Smart App Control немесе Code Integrity өшірілмейді, саясаты айналып өтілмейді.

Қол қою сертификаты/ережесі бұл ортада берілмеген, сондықтан жобаға жалған сертификат не қолтаңба қоспадым. `UseAppHost=false` жеке apphost `.exe` файлын шығармауға көмектеседі, бірақ бұрын журналда анықталған `.dll` қолтаңба талабын шешпейді.

## NuGet және EF Core

Негізгі пакеттер `тапсырма 6.csproj` ішінде бекітілген:

```powershell
dotnet restore
dotnet list package --include-transitive
```

EF CLI жоқ болса, құралды бір рет орнатуға болады:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef database update
```

Жаңа schema өзгерісіне:

```powershell
dotnet ef migrations add MigrationName
dotnet ef database update
```

Қолданба іске қосылғанда `Database.MigrateAsync()` автоматты орындалады. Code Integrity жобаның assembly-ін бұғаттаса, EF CLI де оны жүктей алмауы мүмкін; бұл жағдайда алдымен әкімшінің рұқсаты немесе бекітілген даму ортасы қажет.

## Тексеру

- Құрастыру: Debug және Release `dotnet build` командалары.
- Функционалдық тексерулер: іздеу (аты/тегі/мамандығы), бос нәтиже, пагинация және search параметрін сақтау, CRUD, суретсіз профиль, JPG/PNG, 2 MiB-тан үлкен файл және PDF/EXE бас тартуы.
- Windows саясаты іске қосуға рұқсат бермейінше, HTTP жауаптарын, нақты SQLite миграциясының орындалуын және браузердегі CRUD-ты осы машинада тексеру мүмкін емес. Build сәтті болуы runtime-дың саясаттан өте алатынын білдірмейді.

## NuGet пакеттерін қолмен қосу

Тек `.csproj` пакеттері алынып қалған болса:

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.34
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.34
dotnet restore
```

## Қорғауға арналған скриншоттар

1. Dashboard-та статистика және мамандықтар.
2. Іздеу нәтижесі бар студенттер тізімі.
3. Нәтиже табылмағандағы хабарлама.
4. Пагинацияның келесі беті және сақталған search параметрі.
5. Сурет жүктеу формасы.
6. Жеке студент профилі.
7. (Қосымша) телефон еніне бейімделген Dashboard және тізім.

## GitHub-қа жариялау

GitHub-та бос репозиторий ашып, жоба бумасында:

```powershell
git init
git add .
git commit -m "Build student management system"
git branch -M main
git remote add origin https://github.com/USERNAME/REPOSITORY.git
git push -u origin main
```

`students.db`, `bin/`, `obj/` және пайдаланушы жүктеген файлдар `.gitignore` арқылы репозиторийге қосылмайды.
