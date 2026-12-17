# কার অ্যান্ড বাইক রিসেলিং ফ্র্যাঞ্চাইজি ম্যানেজমেন্ট সিস্টেম (বাংলা ডকুমেন্টেশন)

> **Car & Bike Reselling Franchise Management System** প্রজেক্টের সম্পূর্ণ বাংলা গাইডলাইন। এই ডকুমেন্টেশনটি এমনভাবে তৈরি করা হয়েছে যেন যেকোনো নতুন ডেভেলপার, শিক্ষার্থী বা প্রজেক্ট পরীক্ষক সহজেই বুঝতে পারেন—প্রজেক্টে কোন ফাইল কোথায় আছে, প্রতিটি ফাইল কীভাবে কাজ করে, কোনো বাটনে ক্লিক করলে কোন ফাইলের পর কোন ফাইলে ডাটা যায় এবং ডাটাবেসের সাথে কীভাবে সংযোগ ঘটে।

*(English Technical & SRS Documentation-এর জন্য দেখুন: [README.md](README.md))*

---

## সূচিপত্র

1. [প্রজেক্টের পরিচিতি ও মূল ধারণা](#১-প্রজেক্টের-পরিচিতি-ও-মূল-ধারণা)
2. [ব্যবহৃত প্রযুক্তি ও প্যাকেজসমূহ](#২-ব্যবহৃত-প্রযুক্তি-ও-প্যাকেজসমূহ)
3. [সম্পূর্ণ ফাইল ও ফোল্ডার স্ট্রাকচার](#৩-সম্পূর্ণ-ফাইল-ও-ফোল্ডার-স্ট্রাকচার)
4. [৩-স্তর বিশিষ্ট আর্কিটেকচার (3-Layer Architecture)](#৪-৩-স্তর-বিশিষ্ট-আর্কিটেকচার-3-layer-architecture)
5. [কোন ফাইলের পর কোন ফাইল কাজ করে (Execution Flow)](#৫-কোন-ফাইলের-পর-কোন-ফাইল-কাজ-করে-execution-flow)
6. [ডাটাবেস ডিজাইন ও ER ডায়াগ্রাম (`CarBikeFranchiseDB`)](#৬-ডাটাবেস-ডিজাইন-ও-er-ডায়াগ্রাম-carbikefranchisedb)
7. [ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: রুট ও কনফিগারেশন](#৭-ফাইল-অনুযায়ী-বিস্তারিত-ব্যাখ্যা-রুট-ও-কনফিগারেশন)
8. [ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: Models (ডাটা মডেলসমূহ)](#৮-ফাইল-অনুযায়ী-বিস্তারিত-ব্যাখ্যা-models-ডাটা-মডেলসমূহ)
9. [ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: Helpers (সহায়ক ক্লাসসমূহ)](#৯-ফাইল-অনুযায়ী-বিস্তারিত-ব্যাখ্যা-helpers-সহায়ক-ক্লাসসমূহ)
10. [ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: DAL (Data Access Layer)](#১০-ফাইল-অনুযায়ী-বিস্তারিত-ব্যাখ্যা-dal-data-access-layer)
11. [ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: BLL (Business Logic Layer)](#১১-ফাইল-অনুযায়ী-বিস্তারিত-ব্যাখ্যা-bll-business-logic-layer)
12. [ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: Forms (সকল উইন্ডো ও পপআপ)](#১২-ফাইল-অনুযায়ী-বিস্তারিত-ব্যাখ্যা-forms-সকল-উইন্ডো-ও-পপআপ)
13. [UI কালার থিম ও রেসপনসিভ ডিজাইন সিস্টেম](#১৩-ui-কালার-থিম-ও-রেসপনসিভ-ডিজাইন-সিস্টেম)
14. [বাংলাদেশি ডেমো ডাটা ও ইউজার লগইন তথ্য](#১৪-বাংলাদেশি-ডেমো-ডাটা-ও-ইউজার-লগইন-তথ্য)
15. [প্রজেক্ট সেটআপ ও রান করার সম্পূর্ণ নির্দেশিকা](#১৫-প্রজেক্ট-সেটআপ-ও-রান-করার-সম্পূর্ণ-নির্দেশিকা)
16. [সাধারণ সমস্যা ও সমাধান (Troubleshooting)](#১৬-সাধারণ-সমস্যা-ও-সমাধান-troubleshooting)
17. [ভিভা ও প্রেজেন্টেশনের জন্য গুরুত্বপূর্ণ প্রশ্নোত্তর](#১৭-ভিভা-ও-প্রেজেন্টেশনের-জন্য-গুরুত্বপূর্ণ-প্রশ্নোত্তর)
18. [বাটন-টু-ডাটাবেস সম্পূর্ণ ট্রেস ম্যাপ ও নেভিগেশন ডায়াগ্রাম](#১৮-বাটন-টু-ডাটাবেস-সম্পূর্ণ-ট্রেস-ম্যাপ-ও-নেভিগেশন-ডায়াগ্রাম)

---

## ১. প্রজেক্টের পরিচিতি ও মূল ধারণা

**Car & Bike Reselling Franchise Management System** হলো একটি পূর্ণাঙ্গ ডেস্কটপ অ্যাপ্লিকেশন যা বাংলাদেশের একটি ব্যবহৃত গাড়ি ও মোটরসাইকেল কেনাবেচার ফ্র্যাঞ্চাইজি ব্যবসার জন্য তৈরি করা হয়েছে। এই সিস্টেমে একটি কেন্দ্রীয় কোম্পানির অধীনে বিভিন্ন শহরে (ঢাকা, চট্টগ্রাম, সিলেট) শোরুম বা ফ্র্যাঞ্চাইজি থাকে।

### সিস্টেমে তিন ধরনের ব্যবহারকারী (Role) রয়েছে:

1. **Super Admin (কোম্পানির প্রধান / CEO)**:
   - নতুন ফ্র্যাঞ্চাইজি (শাখা) তৈরি, এডিট ও সক্রিয়/নিষ্ক্রিয় করতে পারেন এবং প্রতিটি শাখার কমিশন/রয়্যালটি শতাংশ (`CommissionPct`) নির্ধারণ করতে পারেন।
   - প্রতিটি ফ্র্যাঞ্চাইজির জন্য একজন করে **Franchise Admin** তৈরি ও নিয়ন্ত্রণ করতে পারেন।
   - গাড়ি ও বাইকের মূল ব্র্যান্ড (`Brands`) পরিচালনা করতে পারেন।
   - কোম্পানির সামগ্রিক বিক্রয়, আয়, রয়্যালটি, মাসিক রিপোর্ট এবং সব শাখার রিভিউ দেখতে পারেন।
2. **Admin (ফ্র্যাঞ্চাইজি ম্যানেজার)**:
   - শুধুমাত্র **নিজের নির্ধারিত ফ্র্যাঞ্চাইজির** গাড়ি ও বাইক যোগ, এডিট, সফট-ডিলিট (`IsActive = 0`) এবং স্ট্যাটাস (`Available`, `Reserved`, `Sold`) পরিবর্তন করতে পারেন।
   - নিজের শাখার কাস্টমার অর্ডার কনফার্ম, ডেলিভারড বা বাতিল করতে পারেন।
   - নিজের শাখার গাড়িতে আসা কাস্টমার রিভিউয়ের উত্তর দিতে পারেন বা অনুপযুক্ত রিভিউ লুকিয়ে রাখতে পারেন।
   - নিজের শাখার ড্যাশবোর্ড ও রিপোর্ট CSV হিসেবে এক্সপোর্ট করতে পারেন।
3. **Customer (ক্রেতা)**:
   - নিজেই অ্যাকাউন্ট রেজিস্ট্রেশন করতে পারেন।
   - সব সক্রিয় শাখার বিক্রয়যোগ্য গাড়ি ও বাইক ১১টি ফিল্টার (ধরন, ব্র্যান্ড, মডেল কিওয়ার্ড, শহর, ফুয়েল, ট্রান্সমিশন, কন্ডিশন, সর্বনিম্ন/সর্বোচ্চ দাম, বছর, মিনিমাম রেটিং) ও ৬টি সর্টিং অপশনের মাধ্যমে খুঁজতে পারেন।
   - গাড়ির বিস্তারিত তথ্য, শোরুমের ঠিকানা, ছবি ও আগের ক্রেতাদের রিভিউ দেখতে পারেন।
   - শপিং কার্টে গাড়ি যুক্ত করতে পারেন এবং একটি নিরাপদ ডাটাবেস ট্রানজেকশনের (`sp_Checkout`) মাধ্যমে অর্ডার ও পেমেন্ট (`COD`, `BankTransfer`, `Card`, `bKash`, `Nagad`) সম্পন্ন করতে পারেন।
   - অর্ডারের স্ট্যাটাস `Delivered` হওয়ার পর ওই গাড়িতে ১ থেকে ৫ স্টার রেটিং ও রিভিউ দিতে পারেন।

---

## ২. ব্যবহৃত প্রযুক্তি ও প্যাকেজসমূহ

| উপাদান | প্রযুক্তি / প্যাকেজ | সংস্করণ / মান | কাজ |
|---|---|---|---|
| **প্রোগ্রামিং ভাষা** | C# | .NET 10 (`Nullable` ও `ImplicitUsings` চালু) | অ্যাপ্লিকেশনের সম্পূর্ণ কোড |
| **UI ফ্রেমওয়ার্ক** | Windows Forms (WinForms) | `net10.0-windows` | ডেস্কটপ গ্রাফিক্যাল ইন্টারফেস |
| **ডাটাবেস** | Microsoft SQL Server | SSMS / Express / LocalDB | ১০টি টেবিল ও স্টোরড প্রসিডিউর সংরক্ষণ |
| **ডাটাবেস ড্রাইভার** | `Microsoft.Data.SqlClient` | `8.0.0` | ADO.NET প্যারামিটারাইজড কুয়েরি ও ট্রানজেকশন |
| **কনফিগারেশন** | `Microsoft.Extensions.Configuration.Json` | `11.0.0` | `appsettings.json` থেকে কানেকশন স্ট্রিং পড়া |
| **চার্ট সাপোর্ট** | `WinForms.DataVisualization` | `1.10.2` | থিমে `Chart` কন্ট্রোল সাপোর্ট ও স্টাইলিং |
| **পাসওয়ার্ড নিরাপত্তা** | PBKDF2-SHA256 | ১৬-বাইট সল্ট, ১,০০,০০০ ইটারেশন | পাসওয়ার্ড নিরাপদ হ্যাশ আকারে সংরক্ষণ |

---

## ৩. সম্পূর্ণ ফাইল ও ফোল্ডার স্ট্রাকচার

প্রজেক্টের মূল ডিরেক্টরিতে (`Car & Bike Reselling/`) প্রতিটি ফোল্ডার ও ফাইল সুনির্দিষ্ট দায়িত্ব অনুযায়ী সাজানো হয়েছে:

```text
Car & Bike Reselling/
│
├── Car & Bike Reselling.csproj              # প্রজেক্ট কনফিগারেশন ও NuGet প্যাকেজ তালিকা
├── appsettings.json                         # SQL Server কানেকশন স্ট্রিং (Server=localhost)
├── Program.cs                               # অ্যাপ্লিকেশন শুরু হওয়ার মূল এন্ট্রি পয়েন্ট
├── Login.cs                                 # লগইন স্ক্রিনের লজিক ও ইভেন্ট হ্যান্ডলিং
├── Login.Designer.cs                        # লগইন স্ক্রিনের UI কন্ট্রোল ও লেআউট
├── AdminDashboard.cs                        # ফ্র্যাঞ্চাইজি অ্যাডমিনের ড্যাশবোর্ড লজিক
├── AdminDashboard.Designer.cs               # AdminDashboard-এর ডিজাইনার ভিত্তি
├── README.md                                # ইংরেজি টেকনিক্যাল ডকুমেন্টেশন
├── README.bn.md                             # সম্পূর্ণ বাংলা ডকুমেন্টেশন (এই ফাইলটি)
│
├── Assets/                                  # গাড়ি/ব্র্যান্ডের ছবি বা মিডিয়া রাখার ফোল্ডার
│
├── Database/
│   └── CarBikeFranchiseDB.sql               # ডাটাবেস, ১০টি টেবিল, ইনডেক্স, sp_Checkout ও ডেমো ডাটা
│
├── Models/                                  # ডাটাবেস টেবিলের C# ক্লাস প্রতিরূপ (১০টি ফাইল)
│   ├── Brand.cs                             # ব্র্যান্ড মডেল
│   ├── Cart.cs                              # কার্ট মডেল
│   ├── CartItem.cs                          # কার্ট আইটেম মডেল
│   ├── Franchise.cs                         # ফ্র্যাঞ্চাইজি (শাখা) মডেল
│   ├── Order.cs                             # অর্ডার মডেল
│   ├── OrderItem.cs                         # অর্ডার আইটেম মডেল
│   ├── Payment.cs                           # পেমেন্ট মডেল
│   ├── Review.cs                            # রিভিউ মডেল
│   ├── User.cs                              # ইউজার মডেল (লকআউট তথ্যসহ)
│   └── Vehicle.cs                           # গাড়ি ও বাইকের মডেল
│
├── Helpers/                                 # পুরো প্রজেক্টে ব্যবহৃত সহায়ক ক্লাস (৫টি ফাইল)
│   ├── DatabaseSeeder.cs                    # অ্যাপ চালু হলেই ডেমো ইউজার, অর্ডার ও রিভিউ সিড করে
│   ├── PasswordHasher.cs                    # PBKDF2-SHA256 হ্যাশ তৈরি ও যাচাই করে
│   ├── Session.cs                           # লগইন করা বর্তমান ইউজারের তথ্য ধরে রাখে
│   ├── Theme.cs                             # পুরো প্রজেক্টের রঙ, ফন্ট, বাটন, গ্রিড ও চার্ট স্টাইল
│   └── Validator.cs                         # ইমেইল, খালি টেক্সট, দাম ও রেটিং যাচাই করে
│
├── DAL/                                     # Data Access Layer (ডাটাবেসের সাথে সরাসরি যোগাযোগ)
│   ├── DbHelper.cs                          # SqlConnection খোলা, প্যারামিটারাইজড কুয়েরি ও টেস্ট
│   └── Repositories/                        # প্রতিটি টেবিলের SQL কাজের জন্য আলাদা ক্লাস (৮টি ফাইল)
│       ├── BrandRepository.cs
│       ├── CartRepository.cs
│       ├── FranchiseRepository.cs
│       ├── OrderRepository.cs
│       ├── ReportRepository.cs
│       ├── ReviewRepository.cs
│       ├── UserRepository.cs
│       └── VehicleRepository.cs
│
├── BLL/                                     # Business Logic Layer (নিয়ম ও নিরাপত্তা যাচাই)
│   └── Services/                            # UI এবং DAL-এর মাঝের সেতু (৮টি ফাইল)
│       ├── AuthService.cs
│       ├── BrandService.cs
│       ├── CartService.cs
│       ├── FranchiseService.cs
│       ├── OrderService.cs
│       ├── ReportService.cs
│       ├── ReviewService.cs
│       └── VehicleService.cs
│
└── Forms/                                   # ইউজার ইন্টারফেস ফর্মসমূহ (উইন্ডো ও পপআপ)
    ├── Common/                              # সবার জন্য সাধারণ ফর্মসমূহ
    │   ├── DatabaseTestForm.cs / .Designer.cs  # SQL Server কানেকশন টেস্ট পপআপ
    │   ├── MainContainer.cs                    # মূল ড্যাশবোর্ড শেল (হেডার + বাম মেনু + কন্টেন্ট)
    │   ├── ProfileForm.cs                      # প্রোফাইল আপডেট ও পাসওয়ার্ড পরিবর্তন পপআপ
    │   └── RegisterForm.cs                     # নতুন কাস্টমার রেজিস্ট্রেশন পপআপ
    ├── SuperAdmin/                          # শুধু SuperAdmin-এর ফর্মসমূহ
    │   ├── SADashboardForm.cs                  # কোম্পানি-ব্যাপী KPI ও পারফরম্যান্স ড্যাশবোর্ড
    │   ├── FranchiseForm.cs                    # ফ্র্যাঞ্চাইজি তৈরি, এডিট ও সক্রিয়/নিষ্ক্রিয় করা
    │   ├── AdminUserForm.cs                    # ফ্র্যাঞ্চাইজি অ্যাডমিন তৈরি ও নিয়ন্ত্রণ
    │   └── BrandForm.cs                        # গাড়ি ও বাইকের ব্র্যান্ড ম্যানেজমেন্ট
    ├── Admin/                               # ফ্র্যাঞ্চাইজি Admin-এর ফর্মসমূহ
    │   ├── VehicleForm.cs                      # নিজের শাখার গাড়ি/বাইক যোগ, এডিট ও ডিলিট
    │   └── OrderManageForm.cs                  # অর্ডার স্ট্যাটাস আপডেট ও রিভিউ মডারেশন
    ├── Customer/                            # ক্রেতা বা Customer-এর ফর্মসমূহ
    │   ├── BrowseForm.cs                       # ১১টি ফিল্টার ও ৬টি সর্টিংসহ গাড়ি খোঁজা
    │   ├── VehicleDetailForm.cs                # গাড়ির ছবি, বিস্তারিত তথ্য ও রিভিউ পপআপ
    │   ├── CartForm.cs                         # শপিং কার্ট ও মোট মূল্য দেখা
    │   ├── CheckoutForm.cs                     # ডেলিভারি ঠিকানা ও পেমেন্ট মেথড দিয়ে অর্ডার
    │   ├── MyOrdersForm.cs                     # নিজের অর্ডার হিস্ট্রি দেখা ও রিভিউ বাটন
    │   └── ReviewForm.cs                       # ১–৫ স্টার রেটিং ও কমেন্ট দেওয়া/এডিট পপআপ
    └── Reports/
        └── ReportViewerForm.cs                 # ৬ ধরনের রিপোর্ট তৈরি ও CSV ফাইল এক্সপোর্ট
```

---

## ৪. ৩-স্তর বিশিষ্ট আর্কিটেকচার (3-Layer Architecture)

এই প্রজেক্টে **৩-স্তর আর্কিটেকচার** ব্যবহার করা হয়েছে। এর মূল নিয়ম হলো:
- **Forms (UI Layer)** কখনোই সরাসরি SQL কুয়েরি লিখে ডাটাবেসে কথা বলবে না।
- **Forms** কথা বলবে **BLL Services**-এর সাথে।
- **BLL Services** যাচাই করবে ইউজারের রোল (`SuperAdmin`, `Admin`, `Customer`) ঠিক আছে কি না এবং ইনপুট ভ্যালিড কি না—তারপর কল করবে **DAL Repositories**।
- **DAL Repositories** `DbHelper.cs`-এর মাধ্যমে **SQL Server**-এ নিরাপদ প্যারামিটারাইজড কুয়েরি পাঠাবে।

```mermaid
flowchart TD
    subgraph UI["১. প্রেজেন্টেশন লেয়ার (Forms / UI)"]
        F1["Login, RegisterForm, MainContainer"]
        F2["SADashboardForm, FranchiseForm, AdminUserForm, BrandForm"]
        F3["AdminDashboard, VehicleForm, OrderManageForm"]
        F4["BrowseForm, VehicleDetailForm, CartForm, CheckoutForm, MyOrdersForm, ReviewForm"]
        F5["ReportViewerForm, ProfileForm, DatabaseTestForm"]
    end

    subgraph BLL["২. বিজনেস লজিক লেয়ার (BLL / Services)"]
        S1["AuthService, FranchiseService, BrandService"]
        S2["VehicleService, CartService, OrderService"]
        S3["ReviewService, ReportService"]
    end

    subgraph DAL["৩. ডাটা অ্যাক্সেস লেয়ার (DAL)"]
        D1["৮টি Repository ক্লাস (User, Franchise, Brand, Vehicle, Cart, Order, Review, Report)"]
        D2["DbHelper.cs (appsettings.json থেকে কানেকশন স্ট্রিং ও SqlClient)"]
    end

    subgraph DB["৪. ডাটাবেস লেয়ার (Microsoft SQL Server)"]
        SQL["CarBikeFranchiseDB (১০টি টেবিল + ২টি ইনডেক্স + dbo.sp_Checkout)"]
    end

    subgraph Help["সহায়ক ও মডেল (Shared)"]
        M["Models/*.cs (১০টি ক্লাস)"]
        H["Helpers: Session, PasswordHasher, Validator, Theme, DatabaseSeeder"]
    end

    UI -->|"ইউজারের কাজ পাঠায়"| BLL
    BLL -->|"রোল ও নিয়ম যাচাই করে পাঠায়"| DAL
    D1 --> D2
    D2 -->|"প্যারামিটারাইজড SQL / Stored Procedure"| SQL
    UI -.->|"থিম ও সেশন ব্যবহার করে"| Help
    BLL -.->|"পাসওয়ার্ড ও সেশন যাচাই করে"| Help
    DAL -.->|"ডাটা অবজেক্ট তৈরি করে"| M
```

### কেন ৩-স্তর আর্কিটেকচার ব্যবহার করা হয়েছে?
১. **নিরাপত্তা (Security)**: UI বাটন লুকানো থাকলেও যদি কোনো ফাংশন ভুলবশত কল হয়, **BLL** সাথে সাথে `UnauthorizedAccessException` দিয়ে আটকে দেবে।
২. **সহজ রক্ষণাবেক্ষণ (Maintainability)**: ভবিষ্যতে ডাটাবেসের কোনো টেবিল বা SQL কুয়েরি পরিবর্তন করলে শুধু `DAL`-এ পরিবর্তন করলেই চলবে, ফর্ম বা ডিজাইনে হাত দিতে হবে না।
৩. **কোড পুনঃব্যবহারযোগ্যতা (Reusability)**: একই `OrderService` বা `VehicleService` একাধিক ফর্ম থেকে সহজেই ব্যবহার করা যায়।

---

## ৫. কোন ফাইলের পর কোন ফাইল কাজ করে (Execution Flow)

এই অংশটি প্রজেক্ট বোঝার জন্য সবচেয়ে গুরুত্বপূর্ণ। এখানে ধাপে ধাপে দেখানো হয়েছে অ্যাপ্লিকেশন চালু হওয়া থেকে শুরু করে প্রতিটি কাজ কোন ফাইলের পর কোন ফাইলে যায়।

### ৫.১ অ্যাপ্লিকেশন চালু হওয়ার ধাপ (Startup Flow)

১. আপনি প্রজেক্ট রান করলে সবার আগে চালু হয় **`Program.cs`**-এর `Main()` মেথড।
২. `ApplicationConfiguration.Initialize()` কল হয়ে উইন্ডোজ ফর্মসের High-DPI ও ডিফল্ট সেটিংস চালু হয়।
৩. এরপর **`Helpers/DatabaseSeeder.cs`**-এর `DatabaseSeeder.EnsureDemoUsersSeeded()` চালু হয়।
   - এটি **`DAL/Repositories/UserRepository.cs`** ও **`FranchiseRepository.cs`** ব্যবহার করে দেখে ৬টি ডেমো অ্যাকাউন্ট (SuperAdmin, ৩ জন Admin, ২ জন Customer) ডাটাবেসে আছে কি না।
   - না থাকলে **`Helpers/PasswordHasher.cs`** দিয়ে পাসওয়ার্ডের আসল PBKDF2-SHA256 হ্যাশ তৈরি করে ডাটাবেসে ইনসার্ট করে।
   - পাশাপাশি `dbo.Orders` ফাঁকা থাকলে ২টি সম্পন্ন হওয়া (`Delivered`) নমুনা অর্ডার, পেমেন্ট (`BankTransfer`, `bKash`) ও রিভিউ সিড করে দেয়।
৪. সবশেষে `Application.Run(new Login())` কল হয়ে **`Login.cs`** ও **`Login.Designer.cs`** স্ক্রিন চালু হয়।
৫. **`Login.cs`**-এর কনস্ট্রাক্টর `InitializeComponent()` → `WireEvents()` → `Theme.ApplyTheme(this)` কল করে নেভি, অরেঞ্জ ও সাদা থিম প্রয়োগ করে।

```mermaid
flowchart LR
    A["Program.cs: Main()"] --> B["ApplicationConfiguration.Initialize()"]
    B --> C["DatabaseSeeder.EnsureDemoUsersSeeded()"]
    C --> D["UserRepository + FranchiseRepository + PasswordHasher"]
    D --> E["Login.cs: new Login()"]
    E --> F["Login.Designer.cs: InitializeComponent()"]
    F --> G["Theme.ApplyTheme(this)"]
```

---

### ৫.২ ডাটাবেস কানেকশন টেস্ট ফ্লো (Database Connection Test)

যদি কেউ নতুন পিসিতে ডাটাবেস ঠিকমতো সংযুক্ত হয়েছে কি না পরীক্ষা করতে চান:
১. **`Login.cs`**-এ থাকা `"Test Database Connection"` লিংকে ক্লিক করলে `lnkTestDb_LinkClicked` ইভেন্ট চালু হয়।
২. এটি **`Forms/Common/DatabaseTestForm.cs`** পপআপ খোলে।
৩. ফর্ম লোড হওয়ার সময় `DbHelper.GetConnectionTargetSummary()` **`appsettings.json`** থেকে সার্ভার ও ডাটাবেসের নাম পড়ে স্ক্রিনে দেখায়।
৪. ইউজার **"Test Connection"** বাটনে ক্লিক করলে `btnTestConnection_Click` কল করে **`DAL/DbHelper.cs`**-এর `TestConnection()`।
৫. `DbHelper.TestConnection()` `SqlConnection` খুলে `SELECT DB_NAME();` কুয়েরি চালায় এবং ফলাফল `"CarBikeFranchiseDB"` হলে সফল বার্তা দেখায়, আর না হলে SQL Error কোড (`4060`, `18456`, `-1`, `2`, `53`) অনুযায়ী সহজ সমাধানের বার্তা দেয়।

---

### ৫.৩ কাস্টমার রেজিস্ট্রেশন ও লগইন ফ্লো (Auth Flow)

```mermaid
sequenceDiagram
    actor User as ব্যবহারকারী
    participant UI as Login.cs / RegisterForm.cs
    participant BLL as BLL/Services/AuthService.cs
    participant Hash as Helpers/PasswordHasher.cs
    participant DAL as DAL/Repositories/UserRepository.cs
    participant DB as SQL Server (dbo.Users)
    participant Nav as Helpers/Session.cs -> MainContainer.cs

    Note over User,DB: নতুন কাস্টমার রেজিস্ট্রেশন ফ্লো
    User->>UI: "New Customer? Register Here" ক্লিক -> তথ্য পূরণ -> Register
    UI->>BLL: RegisterCustomer(name, email, phone, password)
    BLL->>DAL: GetByEmail(email) (আগে থেকে আছে কি না যাচাই)
    DAL->>DB: SELECT ... FROM dbo.Users WHERE Email = @Email
    BLL->>Hash: HashPassword(password) (16-byte salt + PBKDF2-SHA256)
    BLL->>DAL: CreateUser(User with Role='Customer')
    DAL->>DB: INSERT INTO dbo.Users ...
    DB-->>UI: রেজিস্ট্রেশন সফল!

    Note over User,Nav: লগইন ও ৫ বার ভুল চেষ্টায় লকআউট ফ্লো
    User->>UI: Email ও Password দিয়ে Login বাটনে ক্লিক
    UI->>BLL: Login(email, password)
    BLL->>DAL: GetByEmail(email)
    DAL->>DB: SELECT User + FailedLoginAttempts + LockoutEnd
    alt অ্যাকাউন্ট Inactive বা LockoutEnd > Now
        BLL-->>UI: লগইন বাতিল (কত মিনিট লক আছে তা জানায়)
    else সক্রিয় ও আনলকড
        BLL->>Hash: VerifyPassword(password, user.PasswordHash)
        alt পাসওয়ার্ড ভুল হলে
            BLL->>DAL: UpdateFailedLogin(attempts + 1, ৫ বার হলে +১৫ মিনিট লক)
            BLL-->>UI: ভুল পাসওয়ার্ড বার্তা
        else পাসওয়ার্ড সঠিক হলে
            BLL->>DAL: ResetFailedLogin(userId)
            BLL->>Nav: Session.CurrentUser = user
            UI->>Nav: Hide() -> new MainContainer().ShowDialog()
        end
    end
```

---

### ৫.৪ `MainContainer.cs` কীভাবে রোল অনুযায়ী ড্যাশবোর্ড খোলে?

১. লগইন সফল হলে `Login.cs` `Login` উইন্ডোটি `Hide()` করে এবং **`Forms/Common/MainContainer.cs`** চালু করে।
২. `MainContainer.cs` প্রথমে **`Session.CurrentUser`** দেখে নেয় লগইন করা ব্যক্তির রোল কী:
   - **`Role == "SuperAdmin"`** হলে:
     - বাম সাইডবারে তৈরি হয়: `Dashboard`, `Franchises`, `Franchise Admins`, `Vehicle Brands`, `Browse Vehicles`, `Orders & Reviews`, `Reports (CSV)`।
     - ডিফল্ট হোম হিসেবে `contentPanel`-এ লোড হয় **`Forms/SuperAdmin/SADashboardForm.cs`**।
   - **`Role == "Admin"`** হলে:
     - বাম সাইডবারে তৈরি হয়: `Dashboard`, `Manage Vehicles`, `Orders & Reviews`, `Browse Vehicles`, `Reports (CSV)`।
     - ডিফল্ট হোম হিসেবে লোড হয় **`AdminDashboard.cs`**।
   - **`Role == "Customer"`** হলে:
     - বাম সাইডবারে তৈরি হয়: `Browse Vehicles`, `My Cart`, `My Orders`।
     - ডিফল্ট হোম হিসেবে লোড হয় **`Forms/Customer/BrowseForm.cs`**।
৩. সাইডবারের যেকোনো বাটনে ক্লিক করলে `OpenChild(Form child)` মেথডটি আগের চাইল্ড ফর্ম বন্ধ ও ডিসপোজ করে নতুন ফর্মটিকে `TopLevel = false; Dock = DockStyle.Fill;` করে `contentPanel`-এর ভেতরে বসিয়ে দেয়।
৪. উপরের ডানদিকে থাকা **`Profile`** বাটনে ক্লিক করলে **`ProfileForm.cs`** পপআপ খোলে, আর **`Logout`** বাটনে ক্লিক করলে `MainContainer` বন্ধ হয়ে `Login.cs`-এ ফিরে আসে এবং `Session.Clear()` কল হয়ে সেশন মুছে যায়।

---

### ৫.৫ কাস্টমার গাড়ি কেনা থেকে রিভিউ দেওয়া পর্যন্ত সম্পূর্ণ ধাপ

```mermaid
sequenceDiagram
    actor C as Customer
    participant BF as BrowseForm.cs
    participant VD as VehicleDetailForm.cs
    participant CS as CartService.cs -> CartRepository.cs
    participant CF as CartForm.cs & CheckoutForm.cs
    participant OS as OrderService.cs -> OrderRepository.cs
    participant SP as SQL Server: dbo.sp_Checkout
    participant MO as MyOrdersForm.cs -> ReviewForm.cs

    C->>BF: ফিল্টার (Type/Brand/Price/City/Rating) -> Apply Filters
    BF->>C: VehicleService.SearchAvailable() -> তালিকা প্রদর্শন
    C->>VD: "View Details" বা ডাবল ক্লিক -> ছবি, স্পেস ও রিভিউ দেখে
    C->>CS: "Add to Cart" বাটনে ক্লিক
    CS->>SP: Carts ও CartItems টেবিলে যুক্ত (শুধু Available হলে)
    C->>CF: সাইডবার থেকে "My Cart" -> মোট দাম দেখে -> "Proceed to Checkout"
    C->>CF: ডেলিভারি ঠিকানা ও পেমেন্ট মেথড (COD/bKash/Nagad/Card/Bank) -> "Place Order"
    CF->>OS: CheckoutAllCartFranchises(address, method)
    loop কার্টে থাকা প্রতিটি আলাদা FranchiseId-এর জন্য
        OS->>SP: EXEC dbo.sp_Checkout
        SP-->>OS: Orders + OrderItems + Payments তৈরি, Vehicle='Sold', Cart পরিষ্কার
    end
    OS-->>CF: অর্ডার নম্বরসহ কনফার্মেশন পপআপ দেখায়
    Note over C,MO: ফ্র্যাঞ্চাইজি Admin যখন OrderManageForm থেকে স্ট্যাটাস 'Delivered' করে:
    C->>MO: "My Orders" -> অর্ডার আইটেম সিলেক্ট -> "Write / Edit Review"
    MO->>MO: ReviewService.CanCustomerReview() যাচাই (Delivered কি না)
    MO->>C: ReviewForm পপআপ -> ১-৫ স্টার রেটিং ও কমেন্ট সংরক্ষণ
```

---

### ৫.৬ SuperAdmin-এর কাজের ধাপ (ফ্র্যাঞ্চাইজি, অ্যাডমিন ও ব্র্যান্ড ফ্লো)

`ceo@autohub.com` দিয়ে লগইন করলে `MainContainer.cs` প্রথমে **`SADashboardForm.cs`** চালু করে। এখান থেকে কোন বাটনে ক্লিক করলে কোন ফাইল কাজ করে:

1. **ড্যাশবোর্ড লোড (`SADashboardForm.cs`)**:
   - `LoadDashboard()` কল করে `ReportService.GetDashboardKpis()` → `ReportRepository.GetDashboardKpis(null)` → SQL Server থেকে কোম্পানির মোট সক্রিয় ফ্র্যাঞ্চাইজি, স্টক, অর্ডার, আয় (BDT) ও গড় রেটিং এনে ৫টি KPI কার্ডে বসায়।
   - পাশাপাশি `GetFranchisePerformance()`, `GetMonthlySales()` ও `GetTopBrands()` চালিয়ে ৩টি `DataGridView` পূরণ করে।
2. **নতুন ফ্র্যাঞ্চাইজি তৈরি বা এডিট (`FranchiseForm.cs`)**:
   - **Save Franchise** বাটনে ক্লিক → `FranchiseService.SaveFranchise(Franchise)` (শুধু `SuperAdmin` অনুমোদিত; `CommissionPct` `0–100` যাচাই) → `FranchiseRepository.Insert()` বা `Update()` → `dbo.Franchises` টেবিলে সংরক্ষণ।
   - **Activate / Deactivate** বাটনে ক্লিক → `FranchiseService.SetActive()` → `FranchiseRepository.SetActive()` → `IsActive` বিট টগল হয়।
3. **ফ্র্যাঞ্চাইজি অ্যাডমিন তৈরি (`AdminUserForm.cs`)**:
   - ড্রপডাউনে সক্রিয় ফ্র্যাঞ্চাইজি তালিকা লোড হয় `FranchiseService.GetAll(activeOnly: true)` দিয়ে।
   - **Create Admin** বাটনে ক্লিক → `AuthService.CreateFranchiseAdmin(...)` → `PasswordHasher.HashPassword()` → `UserRepository.CreateUser()` (`Role = 'Admin'`, `FranchiseId = নির্বাচিত শাখা`) → `dbo.Users`।
4. **ব্র্যান্ড ম্যানেজমেন্ট (`BrandForm.cs`)**:
   - **Save Brand** বাটনে ক্লিক → `BrandService.SaveBrand()` → `BrandRepository.Insert()` বা `Update()` → `dbo.Brands`।

```mermaid
flowchart TD
    SA["MainContainer (SuperAdmin)"] --> Dash["SADashboardForm -> ReportService -> ReportRepository"]
    SA --> Fran["FranchiseForm -> FranchiseService -> FranchiseRepository -> dbo.Franchises"]
    SA --> Adm["AdminUserForm -> AuthService + PasswordHasher -> UserRepository -> dbo.Users"]
    SA --> Br["BrandForm -> BrandService -> BrandRepository -> dbo.Brands"]
    SA --> Ord["OrderManageForm -> OrderService / ReviewService (সব শাখার ডাটা)"]
    SA --> Rep["ReportViewerForm -> ReportService -> CSV Export"]
```

---

### ৫.৭ Franchise Admin-এর কাজের ধাপ (গাড়ি ইনভেন্টরি, অর্ডার ও স্ট্যাটাস ফ্লো)

`karim@autohub.com` (ঢাকা), `salam@autohub.com` (চট্টগ্রাম) বা `mahmud@autohub.com` (সিলেট) লগইন করলে `MainContainer.cs` স্বয়ংক্রিয়ভাবে **`AdminDashboard.cs`** খোলে।

1. **নিজ শাখার গাড়ি ম্যানেজমেন্ট (`Forms/Admin/VehicleForm.cs`)**:
   - `Type` (`Car`/`Bike`) পরিবর্তন করলে `LoadBrands()` কল হয়ে **`BrandService.GetAll(type)`** থেকে শুধু সেই ধরনের ব্র্যান্ড লোড হয়।
   - **Browse...** বাটনে ক্লিক করলে `OpenFileDialog` খুলে লোকাল কম্পিউটার থেকে গাড়ির ছবি (`ImageUrl`) নেওয়া যায়।
   - **Save Vehicle** বাটনে ক্লিক → `VehicleService.SaveVehicle(Vehicle)` → সার্ভিস জোরপূর্বক `v.FranchiseId = Session.CurrentUser.FranchiseId.Value` সেট করে দেয় (যাতে এক শাখার অ্যাডমিন অন্য শাখার ডাটা পরিবর্তন করতে না পারেন) → `VehicleRepository.Insert()` বা `Update()` → `dbo.Vehicles`।
   - **Delete (Soft)** বাটনে ক্লিক → `VehicleService.DeleteVehicle(id)` → `VehicleRepository.SoftDelete()` → ডাটা ডিলিট না হয়ে `IsActive = 0` হয় (যাতে পুরনো বিক্রয় রেকর্ড নষ্ট না হয়)।
2. **অর্ডার স্ট্যাটাস ও রিভিউ মডারেশন (`Forms/Admin/OrderManageForm.cs`)**:
   - উপরে `dgvOrders`-এ শুধু নিজস্ব ফ্র্যাঞ্চাইজির অর্ডার আসে (`OrderService.GetManageableOrders()` → `OrderRepository.GetFranchiseOrders(FranchiseId)`)।
   - কোনো অর্ডার সিলেক্ট করলে ডানদিকের `dgvItems`-এ `OrderRepository.GetOrderItems(orderId)` চলে আসে।
   - **Update Order Status** বাটনে ক্লিক → `OrderService.UpdateStatus(orderId, newStatus)` → `OrderRepository.UpdateOrderStatus()` একটি **SQL Transaction**-এর ভেতর কাজ করে:
     - `Delivered` হলে: `Orders.Status = 'Delivered'` এবং `Payments.Status = 'Paid'` (সঙ্গে `PaidAt = SYSDATETIME()`) করে।
     - `Cancelled` হলে: `Orders.Status = 'Cancelled'`, ওই অর্ডারের গাড়িগুলোর `Vehicles.Status` পুনরায় `'Available'` করে, এবং `Payments.Status` `'Refunded'` বা `'Failed'` করে।
   - নিচে `dgvReviews`-এ **Post Reply** বা **Hide / Show Review** চাপলে যথাক্রমে `ReviewService.ReplyToReview()` ও `ReviewService.SetVisibility()` চলে।

#### গাড়ির স্ট্যাটাস পরিবর্তন চক্র (`Vehicles.Status`)

```mermaid
stateDiagram-v2
    [*] --> Available : Admin নতুন গাড়ি যোগ করলে
    Available --> Reserved : Admin 'Reserved' সেট করলে
    Reserved --> Available : বুকিং ছেড়ে দিলে
    Available --> Sold : কাস্টমার dbo.sp_Checkout সম্পন্ন করলে
    Reserved --> Sold : Admin সরাসরি 'Sold' সেট করলে
    Sold --> Available : Admin অর্ডার 'Cancelled' করলে
    Available --> SoftDeleted : Admin 'Delete (Soft)' (IsActive = 0) করলে
```

#### অর্ডার ও পেমেন্ট স্ট্যাটাস পরিবর্তন চক্র (`Orders.Status` ও `Payments.Status`)

```mermaid
stateDiagram-v2
    [*] --> Pending : চেকআউট সম্পন্ন (COD হলে Payment=Pending; bKash/Card/Bank/Nagad হলে Payment=Paid)
    Pending --> Confirmed : Admin অর্ডার কনফার্ম করলে
    Confirmed --> Delivered : Admin ডেলিভারি সম্পন্ন করলে (Payment -> Paid)
    Pending --> Cancelled : Admin বাতিল করলে (গাড়ি -> Available, Payment -> Refunded/Failed)
    Confirmed --> Cancelled : Admin বাতিল করলে (গাড়ি -> Available, Payment -> Refunded/Failed)
    Delivered --> [*] : কাস্টমার ReviewForm-এ রিভিউ দিতে পারবেন
```

---

### ৫.৮ রিপোর্ট তৈরি ও CSV এক্সপোর্ট ফ্লো (`ReportViewerForm.cs`)

1. ইউজার `ReportViewerForm.cs`-এ রিপোর্টের ধরন (`Sales Report`, `Inventory Report`, `Order Report`, `Customer Report`, `Review Report`, অথবা SuperAdmin হলে `Franchise Performance Report`) ও তারিখ (`From Date`, `To Date`) নির্বাচন করে **Generate** চাপেন।
2. `LoadReport()` কল করে `ReportService.GetReport(reportType, from, to)`।
3. `ReportService` দেখে নেয় ইউজার `Admin` কি না—`Admin` হলে `franchiseId = Session.CurrentUser.FranchiseId` পাস করে; `SuperAdmin` হলে `null` পাস করে (সব শাখার ডাটা)।
4. `ReportRepository` প্যারামিটারাইজড SQL কুয়েরি চালিয়ে ফলাফল `DataTable`-এ দেয়, যা `dgv.DataSource`-এ দেখানো হয়।
5. **Export CSV** বাটনে ক্লিক করলে `SaveFileDialog` খোলে এবং `EscapeCsv()` হেল্পারের মাধ্যমে কমা/কোটেশন নিরাপদ করে UTF-8 ফরম্যাটে `.csv` ফাইল সেভ করে।

---

### ৫.৯ `dbo.sp_Checkout` স্টোরড প্রসিডিউরের ভেতরের ধাপসমূহ

অর্ডার প্রক্রিয়ার সময় যেন দুটি ক্রেতা একই গাড়ি একসাথে কিনতে না পারেন, সেজন্য SQL Server-এর `dbo.sp_Checkout` স্টোরড প্রসিডিউরটি নিচের মতো করে অ্যাটমিক ট্রানজেকশনে কাজ করে:

```mermaid
flowchart TD
    Start(["EXEC dbo.sp_Checkout(@CustomerId, @FranchiseId, @Address, @Method)"]) --> Tx["BEGIN TRANSACTION"]
    Tx --> GetCart["CustomerId দিয়ে CartId খোঁজা"]
    GetCart -->|"CartId না পেলে"| E2["THROW 50002: Cart is empty -> ROLLBACK"]
    GetCart -->|"CartId পাওয়া গেলে"| Lock["CartItems JOIN Vehicles WITH (UPDLOCK, HOLDLOCK) পরীক্ষা: কোনো গাড়ি Sold বা IsActive=0 কি না"]
    Lock -->|"যেকোনো গাড়ি বিক্রি হয়ে থাকলে"| E1["THROW 50001: Vehicle no longer available -> ROLLBACK"]
    Lock -->|"সব গাড়ি Available থাকলে"| Sum["এই শাখার গাড়িগুলোর মোট দাম (@Total) হিসাব"]
    Sum -->|"Total <= 0"| E3["THROW 50002: No items for this franchise -> ROLLBACK"]
    Sum -->|"Total > 0"| InsO["INSERT INTO dbo.Orders -> @OrderId = SCOPE_IDENTITY()"]
    InsO --> InsOI["INSERT INTO dbo.OrderItems (UnitPrice = Vehicle Price)"]
    InsOI --> InsP["INSERT INTO dbo.Payments (COD হলে Pending, বাকি সব Paid)"]
    InsP --> UpdV["UPDATE dbo.Vehicles SET Status = 'Sold'"]
    UpdV --> DelC["DELETE এই শাখার আইটেমগুলো CartItems থেকে"]
    DelC --> Commit["COMMIT TRANSACTION"]
```

---

## ৬. ডাটাবেস ডিজাইন ও ER ডায়াগ্রাম (`CarBikeFranchiseDB`)

ডাটাবেসটি **`Database/CarBikeFranchiseDB.sql`** স্ক্রিপ্টের মাধ্যমে তৈরি হয়। এতে মোট **১০টি রিলেশনাল টেবিল**, **১৩টি ফরেন কি (Foreign Key)**, **২টি পারফরম্যান্স ইনডেক্স** এবং **১টি ট্রানজেকশনাল স্টোরড প্রসিডিউর (`dbo.sp_Checkout`)** রয়েছে।

```mermaid
erDiagram
    Franchises ||--o{ Users : "১টি শাখায় অনেক Admin"
    Franchises ||--o{ Vehicles : "১টি শাখায় অনেক গাড়ি/বাইক"
    Franchises ||--o{ Orders : "১টি শাখায় অনেক অর্ডার"
    Brands ||--o{ Vehicles : "১টি ব্র্যান্ডের অনেক গাড়ি/বাইক"
    Users ||--|| Carts : "১ জন ক্রেতার ১টি কার্ট"
    Users ||--o{ Orders : "১ জন ক্রেতার অনেক অর্ডার"
    Users ||--o{ Reviews : "১ জন ক্রেতার অনেক রিভিউ"
    Carts ||--o{ CartItems : "কার্টে আইটেম থাকে"
    Vehicles ||--o{ CartItems : "কার্টে গাড়ি থাকে"
    Orders ||--o{ OrderItems : "অর্ডারে আইটেম থাকে"
    Vehicles ||--o{ OrderItems : "অর্ডারে গাড়ি বিক্রি হয়"
    Orders ||--|| Payments : "১টি অর্ডারের ১টি পেমেন্ট"
    Vehicles ||--o{ Reviews : "১টি গাড়িতে অনেক রিভিউ"

    Franchises {
        int FranchiseId PK
        nvarchar Name
        nvarchar City
        nvarchar LicenseNo UK
        decimal CommissionPct
        bit IsActive
    }

    Users {
        int UserId PK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar Role
        int FranchiseId FK
        int FailedLoginAttempts
        datetime2 LockoutEnd
        bit IsActive
    }

    Brands {
        int BrandId PK
        nvarchar BrandName UK
        nvarchar VehicleType UK
    }

    Vehicles {
        int VehicleId PK
        int FranchiseId FK
        int BrandId FK
        nvarchar VehicleType
        nvarchar Model
        decimal Price
        nvarchar RegistrationNo UK
        nvarchar Status
        bit IsActive
    }

    Carts {
        int CartId PK
        int CustomerId UK_FK
    }

    CartItems {
        int CartItemId PK
        int CartId FK
        int VehicleId FK
    }

    Orders {
        int OrderId PK
        int CustomerId FK
        int FranchiseId FK
        decimal TotalAmount
        nvarchar Status
        nvarchar ShippingAddress
    }

    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int VehicleId FK
        decimal UnitPrice
    }

    Payments {
        int PaymentId PK
        int OrderId UK_FK
        nvarchar Method
        decimal Amount
        nvarchar Status
    }

    Reviews {
        int ReviewId PK
        int VehicleId FK
        int CustomerId FK
        tinyint Rating
        nvarchar Comment
        nvarchar AdminReply
        bit IsVisible
    }
```

### ডাটাবেসের ১০টি টেবিলের সংক্ষিপ্ত কাজ:
১. **`Franchises`**: কোম্পানির প্রতিটি শাখার নাম, শহর, ঠিকানা, ফোন, বিআরটিএ/ট্রেড লাইসেন্স নম্বর এবং কমিশন শতাংশ (`0–100`) রাখে।
২. **`Users`**: সকল ইউজারের তথ্য রাখে। `Role` শুধু `'SuperAdmin'`, `'Admin'`, বা `'Customer'` হতে পারে। `Admin` হলে অবশ্যই একটি `FranchiseId` থাকতে হবে (`CK_Users_AdminFranchise`)। এতে `FailedLoginAttempts` ও `LockoutEnd` কলামও আছে।
৩. **`Brands`**: `Car` ও `Bike`-এর ব্র্যান্ড নাম রাখে। একই ব্র্যান্ড নাম ও ধরন দ্বিতীয়বার যোগ করা যায় না (`UQ_Brands_Name_Type`)।
৪. **`Vehicles`**: প্রতিটি গাড়ি/বাইকের পূর্ণ বিবরণ, দাম (BDT), মাইলেজ, ফুয়েল, ট্রান্সমিশন, কন্ডিশন, ইউনিক `RegistrationNo`, স্ট্যাটাস (`Available`, `Reserved`, `Sold`) এবং সফট-ডিলিট ফ্ল্যাগ `IsActive` রাখে।
৫. **`Carts`**: প্রতিটি কাস্টমারের জন্য সর্বোচ্চ ১টি সক্রিয় কার্ট রাখে (`CustomerId UNIQUE`)।
৬. **`CartItems`**: কার্টের ভেতরের গাড়ি রাখে। একই কার্টে একই গাড়ি দুইবার যোগ করা যাবে না (`UQ_CartItems_Cart_Vehicle`)।
৭. **`Orders`**: ক্রেতার অর্ডারের তারিখ, মোট টাকা, ডেলিভারি ঠিকানা এবং স্ট্যাটাস (`Pending`, `Confirmed`, `Delivered`, `Cancelled`) রাখে।
৮. **`OrderItems`**: কোন অর্ডারে কোন গাড়ি কত দামে বিক্রি হয়েছে তা ঐতিহাসিক রেকর্ড হিসেবে সংরক্ষণ করে।
৯. **`Payments`**: প্রতিটি অর্ডারের বিপরীতে ১টি পেমেন্ট রেকর্ড (`COD`, `BankTransfer`, `Card`, `bKash`, `Nagad`) ও পেমেন্ট স্ট্যাটাস (`Pending`, `Paid`, `Failed`, `Refunded`) রাখে।
১০. **`Reviews`**: ক্রেতাদের ১–৫ স্টার রেটিং, সর্বোচ্চ ৫০০ অক্ষরের কমেন্ট, অ্যাডমিনের উত্তর (`AdminReply`) এবং মডারেশন ফ্ল্যাগ (`IsVisible`) রাখে। একজন ক্রেতা একটি গাড়িতে একবারই রিভিউ দিতে পারেন (`UQ_Reviews_Vehicle_Customer`)।

### ৬.২ সবগুলো টেবিলের কলাম-বাই-কলাম পূর্ণ ডাটা ডিকশনারি

#### ১. `dbo.Franchises`
| কলাম | ডাটা টাইপ | Null | শর্ত ও বর্ণনা |
|---|---|---|---|
| `FranchiseId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` (স্বয়ংক্রিয় ক্রমিক নম্বর) |
| `Name` | `NVARCHAR(120)` | NOT NULL | ফ্র্যাঞ্চাইজি/শোরুমের নাম |
| `City` | `NVARCHAR(80)` | NOT NULL | শহরের নাম (যেমন: Dhaka, Chattogram, Sylhet) |
| `Address` | `NVARCHAR(250)` | NOT NULL | শোরুমের পূর্ণ ঠিকানা |
| `Phone` | `NVARCHAR(25)` | NOT NULL | যোগাযোগের ফোন নম্বর |
| `LicenseNo` | `NVARCHAR(60)` | NOT NULL | `UNIQUE` — বিআরটিএ/ট্রেড লাইসেন্স নম্বর |
| `CommissionPct` | `DECIMAL(5,2)` | NOT NULL | `DEFAULT 5.00`, `CHECK (0.00 থেকে 100.00)` |
| `IsActive` | `BIT` | NOT NULL | `DEFAULT 1` (১ = সক্রিয়, ০ = নিষ্ক্রিয়) |
| `CreatedAt` | `DATETIME2` | NOT NULL | `DEFAULT SYSDATETIME()` |

#### ২. `dbo.Users`
| কলাম | ডাটা টাইপ | Null | শর্ত ও বর্ণনা |
|---|---|---|---|
| `UserId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `FullName` | `NVARCHAR(120)` | NOT NULL | ব্যবহারকারীর পূর্ণ নাম |
| `Email` | `NVARCHAR(150)` | NOT NULL | `UNIQUE` লগইন ইমেইল |
| `PasswordHash` | `NVARCHAR(256)` | NOT NULL | PBKDF2-SHA256 `salt:hash` স্ট্রিং |
| `Phone` | `NVARCHAR(25)` | NULL | মোবাইল নম্বর |
| `Role` | `NVARCHAR(20)` | NOT NULL | `CHECK (Role IN ('SuperAdmin', 'Admin', 'Customer'))` |
| `FranchiseId` | `INT` | NULL | `FK -> Franchises`, `Admin` হলে অবশ্যই নট-নাল হতে হবে |
| `FailedLoginAttempts` | `INT` | NOT NULL | `DEFAULT 0` (৫ বার ভুল হলে অ্যাকাউন্ট লক) |
| `LockoutEnd` | `DATETIME2` | NULL | অ্যাকাউন্ট আনলক হওয়ার সময় |
| `IsActive` | `BIT` | NOT NULL | `DEFAULT 1` |
| `CreatedAt` | `DATETIME2` | NOT NULL | `DEFAULT SYSDATETIME()` |

#### ৩. `dbo.Brands`
| কলাম | ডাটা টাইপ | Null | শর্ত ও বর্ণনা |
|---|---|---|---|
| `BrandId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `BrandName` | `NVARCHAR(80)` | NOT NULL | ব্র্যান্ডের নাম (`Toyota`, `Yamaha` ইত্যাদি) |
| `VehicleType` | `NVARCHAR(10)` | NOT NULL | `CHECK (VehicleType IN ('Car', 'Bike'))` ও `UNIQUE (BrandName, VehicleType)` |

#### ৪. `dbo.Vehicles`
| কলাম | ডাটা টাইপ | Null | শর্ত ও বর্ণনা |
|---|---|---|---|
| `VehicleId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `FranchiseId` | `INT` | NOT NULL | `FK -> Franchises(FranchiseId)` |
| `BrandId` | `INT` | NOT NULL | `FK -> Brands(BrandId)` |
| `VehicleType` | `NVARCHAR(10)` | NOT NULL | `CHECK (VehicleType IN ('Car', 'Bike'))` |
| `Model` | `NVARCHAR(100)` | NOT NULL | গাড়ি/বাইকের মডেল নাম |
| `ManufactureYear` | `INT` | NOT NULL | `CHECK (1980 থেকে 2100)` |
| `Price` | `DECIMAL(18,2)` | NOT NULL | `CHECK (Price > 0)` (BDT টাকায়) |
| `Mileage` | `INT` | NOT NULL | `CHECK (Mileage >= 0)` (কিলোমিটার) |
| `FuelType` | `NVARCHAR(30)` | NOT NULL | `Petrol`, `Diesel`, `Electric`, `Hybrid`, `CNG`, `Octane` |
| `Transmission` | `NVARCHAR(30)` | NOT NULL | `Manual`, `Automatic`, `CVT`, `Semi-Automatic` |
| `Color` | `NVARCHAR(40)` | NOT NULL | গাড়ির রঙ |
| `Condition` | `NVARCHAR(30)` | NOT NULL | `New`, `Like New`, `Good`, `Fair`, `Used` |
| `RegistrationNo` | `NVARCHAR(40)` | NOT NULL | `UNIQUE` রেজিস্ট্রেশন নম্বর |
| `Description` | `NVARCHAR(1000)` | NULL | বিস্তারিত বিবরণ |
| `ImageUrl` | `NVARCHAR(500)` | NULL | ছবির লোকাল ফাইল পাথ |
| `Status` | `NVARCHAR(20)` | NOT NULL | `DEFAULT 'Available'` (`Available`, `Reserved`, `Sold`) |
| `IsActive` | `BIT` | NOT NULL | `DEFAULT 1` (সফট-ডিলিট ফ্ল্যাগ) |
| `CreatedAt` | `DATETIME2` | NOT NULL | `DEFAULT SYSDATETIME()` |

#### ৫–১০. `Carts`, `CartItems`, `Orders`, `OrderItems`, `Payments`, `Reviews`
| টেবিল | মূল কলাম ও শর্তাবলি |
|---|---|
| **`Carts`** | `CartId` (PK), `CustomerId` (UNIQUE FK → `Users`), `CreatedAt` |
| **`CartItems`** | `CartItemId` (PK), `CartId` (FK → `Carts` ON DELETE CASCADE), `VehicleId` (FK → `Vehicles`), `UNIQUE (CartId, VehicleId)`, `AddedAt` |
| **`Orders`** | `OrderId` (PK), `CustomerId` (FK), `FranchiseId` (FK), `OrderDate`, `TotalAmount` (`>= 0`), `Status` (`Pending`, `Confirmed`, `Delivered`, `Cancelled`), `ShippingAddress` |
| **`OrderItems`** | `OrderItemId` (PK), `OrderId` (FK), `VehicleId` (FK), `UnitPrice` (`> 0`) |
| **`Payments`** | `PaymentId` (PK), `OrderId` (UNIQUE FK → `Orders`), `Method` (`COD`, `BankTransfer`, `Card`, `bKash`, `Nagad`), `Amount` (`> 0`), `Status` (`Pending`, `Paid`, `Failed`, `Refunded`), `PaidAt` |
| **`Reviews`** | `ReviewId` (PK), `VehicleId` (FK), `CustomerId` (FK), `Rating` (`1–5`), `Comment` (`NVARCHAR(500)`), `AdminReply` (`NVARCHAR(500)`), `IsVisible` (`BIT DEFAULT 1`), `UNIQUE (VehicleId, CustomerId)` |

### ৬.৩ পারফরম্যান্স ইনডেক্স ও ডাটা সুরক্ষা নীতি
- **`IX_Vehicles_Filter`**: `Vehicles (Status, IsActive, VehicleType, FranchiseId, BrandId, Price)` কলামে তৈরি নন-ক্লাস্টারড ইনডেক্স, যা ব্রাউজিং ও ফিল্টারিং কুয়েরিকে দ্রুতগতির রাখে।
- **`IX_Orders_Report`**: `Orders (FranchiseId, OrderDate, Status)` কলামে তৈরি ইনডেক্স, যা ড্যাশবোর্ড KPI এবং তারিখ-ভিত্তিক রিপোর্টকে দ্রুত চালায়।
- **ঐতিহাসিক রেকর্ড সংরক্ষণ**: `Orders`, `OrderItems`, `Payments`, `Vehicles`, ও `Reviews`-এ `ON DELETE CASCADE` না দিয়ে `ON DELETE NO ACTION` ও সফট-ডিলিট (`IsActive = 0`) ব্যবহার করা হয়েছে যাতে অতীতের আর্থিক বা বিক্রয় হিসাব কখনোই মুছে না যায়।

---

## ৭. ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: রুট ও কনফিগারেশন

| ফাইল | বিস্তারিত কাজ |
|---|---|
| **`Car & Bike Reselling.csproj`** | এটি .NET প্রজেক্ট ফাইল। এখানে `net10.0-windows`, `UseWindowsForms=true`, `RootNamespace=Car___Bike_Reselling`, তিনটি NuGet প্যাকেজ (`Microsoft.Data.SqlClient 8.0.0`, `Microsoft.Extensions.Configuration.Json 11.0.0`, `WinForms.DataVisualization 1.10.2`) এবং `appsettings.json` আউটপুট ফোল্ডারে কপি করার নির্দেশ (`PreserveNewest`) দেওয়া আছে। |
| **`appsettings.json`** | এখানে `DefaultConnection` কানেকশন স্ট্রিং থাকে: `Server=localhost;Database=CarBikeFranchiseDB;Integrated Security=True;TrustServerCertificate=True;`। কোডের ভেতর পাসওয়ার্ড বা সার্ভার নাম হার্ডকোড না করে এই ফাইলে রাখা হয়েছে। |
| **`Program.cs`** | প্রজেক্টের প্রারম্ভিক ফাইল। এটি প্রথমে UI কনফিগার করে, তারপর `DatabaseSeeder.EnsureDemoUsersSeeded()` দিয়ে ডেমো ডাটা নিশ্চিত করে এবং `Login` ফর্ম চালু করে। |
| **`Login.cs` ও `Login.Designer.cs`** | বাম পাশে নেভি রঙের ব্র্যান্ডিং ও ডেমো অ্যাকাউন্ট প্যানেল এবং ডান পাশে সাদা লগইন ফর্ম দেখায়। এখান থেকে `AuthService.Login()` কল হয়, অথবা `DatabaseTestForm` এবং `RegisterForm` পপআপ খোলা যায়। |
| **`AdminDashboard.cs` ও `.Designer.cs`** | ফ্র্যাঞ্চাইজি `Admin`-দের হোম স্ক্রিন। এখানে ৫টি KPI কার্ড (Stock, Pending Orders, Total Orders, Revenue, Avg Rating) এবং দুটি গ্রিড (Monthly Sales, Top Selling Brands) থাকে যা শুধু নিজের ফ্র্যাঞ্চাইজির ডাটা দেখায়। |

---

## ৮. ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: Models (ডাটা মডেলসমূহ)

`Models/` ফোল্ডারের প্রতিটি ক্লাস সরাসরি ডাটাবেসের একটি টেবিলের কলামগুলোকে C# প্রপার্টি হিসেবে প্রকাশ করে:

| ফাইল | ক্লাস ও মূল প্রপার্টিসমূহ | কোন টেবিলের প্রতিরূপ |
|---|---|---|
| `Models/Franchise.cs` | `FranchiseId`, `Name`, `City`, `Address`, `Phone`, `LicenseNo`, `CommissionPct`, `IsActive`, `CreatedAt` | `dbo.Franchises` |
| `Models/User.cs` | `UserId`, `FullName`, `Email`, `PasswordHash`, `Phone`, `Role`, `FranchiseId`, `FailedLoginAttempts`, `LockoutEnd`, `IsActive`, `CreatedAt` | `dbo.Users` |
| `Models/Brand.cs` | `BrandId`, `BrandName`, `VehicleType` | `dbo.Brands` |
| `Models/Vehicle.cs` | `VehicleId`, `FranchiseId`, `BrandId`, `VehicleType`, `Model`, `ManufactureYear`, `Price`, `Mileage`, `FuelType`, `Transmission`, `Color`, `Condition`, `RegistrationNo`, `Description`, `ImageUrl`, `Status`, `IsActive`, `CreatedAt` | `dbo.Vehicles` |
| `Models/Cart.cs` | `CartId`, `CustomerId`, `CreatedAt` | `dbo.Carts` |
| `Models/CartItem.cs` | `CartItemId`, `CartId`, `VehicleId`, `AddedAt` | `dbo.CartItems` |
| `Models/Order.cs` | `OrderId`, `CustomerId`, `FranchiseId`, `OrderDate`, `TotalAmount`, `Status`, `ShippingAddress` | `dbo.Orders` |
| `Models/OrderItem.cs` | `OrderItemId`, `OrderId`, `VehicleId`, `UnitPrice` | `dbo.OrderItems` |
| `Models/Payment.cs` | `PaymentId`, `OrderId`, `Method`, `Amount`, `Status`, `PaidAt` | `dbo.Payments` |
| `Models/Review.cs` | `ReviewId`, `VehicleId`, `CustomerId`, `Rating`, `Comment`, `AdminReply`, `IsVisible`, `CreatedAt` | `dbo.Reviews` |

---

## ৯. ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: Helpers (সহায়ক ক্লাসসমূহ)

### ৯.১ `Helpers/Theme.cs`
পুরো অ্যাপ্লিকেশনের ডিজাইন এককভাবে নিয়ন্ত্রণ করে। এতে নির্ধারিত ব্র্যান্ড রঙ রয়েছে:
- `Primary` = `#1E3A5F` (নেভি ব্লু)
- `Accent` = `#F28C28` (কমলা/অরেঞ্জ)
- `Background` = `#F4F6F8` (হালকা ধূসর)
- `White` / `TextLight` = `#FFFFFF` (সাদা)
- `TextDark` = `#1E3A5F` (নেভি ব্লু লেখা)
- `Error` = গাঢ় লাল (`RGB(180, 35, 24)`) — শুধুমাত্র এরর লেখার জন্য অনুমোদিত।

**মূল মেথডসমূহ**:
- `ApplyTheme(Form)`: ফর্ম ও তার ভেতরের সব চাইল্ড কন্ট্রোলে রিকার্সিভভাবে রঙ, `Segoe UI 10pt` ফন্ট ও ফ্ল্যাট স্টাইল বসায়।
- `StyleButton(Button, bool isPrimaryAction)`: প্রাইমারি অ্যাকশন বাটনকে অরেঞ্জ (`Accent`) এবং সেকেন্ডারি বাটনকে নেভি (`Primary`) রঙে সাদা লেখাসহ ফ্ল্যাট ও হ্যান্ড কার্সার দেয়; লেখার মাপ অনুযায়ী (`TextRenderer.MeasureText`) বাটন ছোট হলে স্বয়ংক্রিয়ভাবে প্রস্থ/উচ্চতা বাড়ায় যাতে লেখা কখনো কেটে না যায়।
- `StyleGrid(DataGridView)`: হেডারে নেভি ব্যাকগ্রাউন্ড, সাদা লেখা, বিকল্প সারিতে হালকা ধূসর, সিলেকশনে অরেঞ্জ রঙ, সেল বর্ডারহীন ক্লিন ডিজাইন এবং ডাটা বাইন্ড হলে `Fill` বা `AllCells` স্বয়ংক্রিয় কলাম মাপ সেট করে।
- `CreateFieldBlock(string label, Control input, int width, string panelTag)`: প্রতিটি ফর্মে লেবেল ও ইনপুট বক্সকে ওভারল্যাপহীনভাবে ৬৪ পিক্সেল ব্লকে সাজিয়ে দেয়।
- এছাড়া `StyleTextBox`, `StyleComboBox`, `StylePanel`, `StyleLabel`, `StyleLinkLabel`, `StyleMenuStrip`, `StyleTabControl` ও `StyleChart(Chart)` মেথড রয়েছে।

### ৯.২ `Helpers/PasswordHasher.cs`
- `HashPassword(string password)`: `RandomNumberGenerator.GetBytes(16)` দিয়ে ১৬-বাইট সল্ট তৈরি করে `Rfc2898DeriveBytes.Pbkdf2` (SHA-256, `100,000` ইটারেশন) ব্যবহার করে ৩২-বাইট হ্যাশ তৈরি করে এবং `"Base64Salt:Base64Hash"` ফরম্যাটে রিটার্ন করে।
- `VerifyPassword(string password, string storedHash)`: সল্ট ও হ্যাশ আলাদা করে পুনরায় হ্যাশ তৈরি করে এবং `CryptographicOperations.FixedTimeEquals` দিয়ে নিরাপদ তুলনা করে।

### ৯.৩ `Helpers/Session.cs`
- `Session.CurrentUser`: লগইন করা ইউজারের `User` অবজেক্ট (`UserId`, `FullName`, `Role`, `FranchiseId` ইত্যাদি) পুরো অ্যাপ চলাকালীন ধরে রাখে।
- `Session.IsLoggedIn`: কেউ লগইন করা আছে কি না `true/false` জানায়।
- `Session.Clear()`: লগআউট করলে সেশন খালি করে দেয়।

### ৯.৪ `Helpers/Validator.cs`
- `IsNonEmpty`, `IsValidEmail` (Regex দিয়ে যাচাই), `IsPositiveDecimal`, `IsValidRating` (`1..5`) মেথডগুলো ইনপুট যাচাইয়ে সাহায্য করে।

### ৯.৫ `Helpers/DatabaseSeeder.cs`
- অ্যাপ স্টার্টআপে `EnsureDemoUsersSeeded()` চালিয়ে ৬টি বাংলাদেশি ডেমো ইউজার অ্যাকাউন্ট ও ২টি নমুনা ডেলিভারড অর্ডার, পেমেন্ট ও রিভিউ নিরাপদভাবে ডাটাবেসে নিশ্চিত করে।

---

## ১০. ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: DAL (Data Access Layer)

### ১০.১ `DAL/DbHelper.cs`
ডাটাবেস সংযোগ ও SQL চালানোর কেন্দ্রীয় ক্লাস:
- `GetConnectionString()`: `appsettings.json` থেকে `DefaultConnection` পড়ে।
- `GetConnectionTargetSummary()`: পাসওয়ার্ড গোপন রেখে সার্ভার, ডাটাবেস ও অথেনটিকেশন মোডের সারাংশ রিটার্ন করে।
- `CreateConnection()` / `OpenConnection()`: `SqlConnection` তৈরি ও ওপেন করে।
- `ExecuteNonQuery(...)`: `INSERT`, `UPDATE`, `DELETE` চালায়।
- `ExecuteScalar(...)`: একক মান (`COUNT`, `SCOPE_IDENTITY()`, `DB_NAME()`) রিটার্ন করে।
- `ExecuteDataTable(...)`: `SELECT` কুয়েরির ফলাফল `DataTable`-এ ভরে রিটার্ন করে।
- `TestConnection(out dbName, out message)`: `SELECT DB_NAME()` চালিয়ে `CarBikeFranchiseDB` যাচাই করে এবং SQL এরর নম্বর (`4060`, `18456`, `-1`, `2`, `53`) বুঝে বাংলা/ইংরেজি ব্যবহারবান্ধব সমাধান বার্তা তৈরি করে।

### ১০.২ ৮টি রিপোজিটরি (`DAL/Repositories/*.cs`)

| রিপোজিটরি | মূল মেথডসমূহ | ডাটাবেসে কী কাজ করে |
|---|---|---|
| **`UserRepository.cs`** | `GetByEmail`, `GetById`, `CreateUser`, `UpdateFailedLogin`, `ResetFailedLogin`, `UpdateProfile`, `UpdatePassword`, `GetAllAdmins`, `SetUserActive` | `dbo.Users` টেবিলে লগইন তথ্য পড়া, ভুল চেষ্টা গণনা ও লকআউট আপডেট, প্রোফাইল/পাসওয়ার্ড পরিবর্তন এবং ফ্র্যাঞ্চাইজি অ্যাডমিন তালিকা পড়া। |
| **`FranchiseRepository.cs`** | `GetAll(activeOnly)`, `GetById`, `Insert`, `Update`, `SetActive` | `dbo.Franchises` টেবিলে শাখা তৈরি, এডিট ও সক্রিয়/নিষ্ক্রিয় করা। |
| **`BrandRepository.cs`** | `GetAll(vehicleType)`, `Insert`, `Update` | `dbo.Brands` টেবিল থেকে `Car`/`Bike` অনুযায়ী ব্র্যান্ড লোড, নতুন যোগ ও আপডেট করা। |
| **`VehicleRepository.cs`** | `SearchAvailable(...)`, `GetByFranchise`, `GetDetailsById`, `Insert`, `Update`, `SoftDelete`, `UpdateStatus` | ১১টি প্যারামিটারসহ `AVG(Rating)` ও `COUNT(ReviewId)` যুক্ত করে সার্চ করা; নিজস্ব শাখার গাড়ি যোগ/এডিট ও `IsActive = 0` করে সফট-ডিলিট করা। |
| **`CartRepository.cs`** | `GetOrCreateCartId`, `AddToCart`, `RemoveCartItem`, `RemoveUnavailableItems`, `GetCartItems` | কাস্টমারের কার্ট খোঁজা/তৈরি, ডুপ্লিকেট ও অপ্রাপ্য গাড়ি আটকে `Available` গাড়ি কার্টে যোগ ও মুছে ফেলা। |
| **`OrderRepository.cs`** | `CheckoutFranchise`, `GetCustomerOrders`, `GetFranchiseOrders`, `GetOrderItems`, `UpdateOrderStatus` | `dbo.sp_Checkout` চালানো; এবং অ্যাডমিন অর্ডার `Delivered` করলে পেমেন্ট `Paid` করা বা `Cancelled` করলে গাড়ির স্ট্যাটাস আবার `Available` করে দেওয়া। |
| **`ReviewRepository.cs`** | `HasDeliveredOrderForVehicle`, `GetOwnReview`, `UpsertReview`, `DeleteOwnReview`, `GetVehicleReviews`, `GetAllReviews`, `SetVisibility`, `SetAdminReply` | ডেলিভারড অর্ডার আছে কি না যাচাই, কাস্টমারের রিভিউ ইনসার্ট/আপডেট/ডিলিট এবং অ্যাডমিন রিপ্লাই ও ভিজিবিলিটি নিয়ন্ত্রণ। |
| **`ReportRepository.cs`** | `GetDashboardKpis`, `GetMonthlySales`, `GetFranchisePerformance`, `GetCarVsBikeShare`, `GetTopBrands`, `GetSalesReport`, `GetInventoryReport`, `GetOrderReport`, `GetCustomerReport`, `GetReviewReport` | ড্যাশবোর্ডের KPI ও তারিখ-ভিত্তিক ৬ ধরনের রিপোর্ট কুয়েরি (রয়্যালটি হিসাবসহ) চালানো। |

---

## ১১. ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: BLL (Business Logic Layer)

`BLL/Services/` ফোল্ডারের প্রতিটি সার্ভিস ক্লাস সিকিউরিটি ও বিজনেস রুলস নিশ্চিত করে:

| সার্ভিস | প্রধান দায়িত্ব ও নিরাপত্তা নিয়ম |
|---|---|
| **`AuthService.cs`** | ইমেইল/পাসওয়ার্ড ভ্যালিডেশন, ৫ বার ভুল পাসওয়ার্ডে ১৫ মিনিটের লকআউট, কাস্টমার সেল্ফ-রেজিস্ট্রেশন (`Role = "Customer"`), শুধুমাত্র `SuperAdmin`-কে দিয়ে নতুন `Admin` তৈরি, প্রোফাইল ও পাসওয়ার্ড পরিবর্তন। |
| **`FranchiseService.cs`** | `SaveFranchise` ও `SetActive` শুধু `SuperAdmin`-এর জন্য সীমাবদ্ধ; কমিশন `0–100%` যাচাই। |
| **`BrandService.cs`** | `SaveBrand` শুধু `SuperAdmin`-এর জন্য অনুমোদিত এবং ধরন শুধু `"Car"` বা `"Bike"` হতে পারবে। |
| **`VehicleService.cs`** | `SearchAvailable` ও `GetDetails` সবার জন্য উন্মুক্ত; কিন্তু `SaveVehicle`, `DeleteVehicle`, `UpdateStatus` শুধু `Admin` করতে পারবে এবং গাড়িটি সবসময় `Session.CurrentUser.FranchiseId`-তে লক থাকবে। |
| **`CartService.cs`** | কার্টের সব ফাংশন শুধুমাত্র `Customer` রোলের জন্য সীমাবদ্ধ। |
| **`OrderService.cs`** | চেকআউটের সময় কার্টের গাড়িগুলোকে ফ্র্যাঞ্চাইজি অনুযায়ী ভাগ করে প্রতি শাখার জন্য আলাদা `sp_Checkout` চালায়। যদি এর মাঝে কোনো গাড়ি বিক্রি হয়ে যায় (`SqlException 50001`), তবে সেটিকে কার্ট থেকে সরিয়ে ক্রেতাকে সতর্ক করে। অর্ডার স্ট্যাটাস আপডেট শুধু `Admin` (নিজ শাখা) বা `SuperAdmin` করতে পারবে। |
| **`ReviewService.cs`** | শুধুমাত্র যেসব কাস্টমারের অর্ডার `Delivered` হয়েছে তারাই ১–৫ স্টার রেটিং ও সর্বোচ্চ ৫০০ অক্ষরের রিভিউ দিতে পারবে। মডারেশন (`SetVisibility`, `ReplyToReview`) শুধু `Admin` বা `SuperAdmin`-এর জন্য। |
| **`ReportService.cs`** | `Admin` লগইন থাকলে স্বয়ংক্রিয়ভাবে শুধু তার নিজস্ব `FranchiseId`-এর ডাটা ফিল্টার করে। `"Franchise Performance Report"` শুধুমাত্র `SuperAdmin` দেখতে পারেন। |

---

## ১২. ফাইল অনুযায়ী বিস্তারিত ব্যাখ্যা: Forms (সকল উইন্ডো ও পপআপ)

### সাধারণ ফর্ম ও পপআপ (`/` ও `Forms/Common/`)
1. **`Login.cs` / `.Designer.cs`**: বাম পাশে নেভি ব্র্যান্ডিং ও ডেমো অ্যাকাউন্ট গাইড, ডান পাশে আন্ডারলাইন ইনপুট ও অরেঞ্জ/নেভি বাটন।
2. **`RegisterForm.cs`** (পপআপ): নতুন ক্রেতার অ্যাকাউন্ট তৈরির মডাল ডায়ালগ (পাসওয়ার্ড কনফার্মেশনসহ)।
3. **`DatabaseTestForm.cs` / `.Designer.cs`** (পপআপ): `appsettings.json`-এর সার্ভার ও ডাটাবেসের তথ্য দেখিয়ে `Test Connection` বাটনে SQL Server যাচাই করে।
4. **`MainContainer.cs`**: লগইন-পরবর্তী মূল কন্টেইনার। উপরে হেডার বার (`Profile` ও `Logout`), বামে ডাইনামিক রোল-মেনু সাইডবার এবং মাঝে সব চাইল্ড ফর্ম দেখানোর জায়গা।
5. **`ProfileForm.cs`** (পপআপ): নিজের নাম, ফোন আপডেট এবং বর্তমান পাসওয়ার্ড দিয়ে নতুন পাসওয়ার্ড সেট করার পপআপ।

### SuperAdmin ফর্ম (`Forms/SuperAdmin/`)
6. **`SADashboardForm.cs`**: ৫টি KPI কার্ড (`Active Franchises`, `Vehicles In Stock`, `Total Orders`, `Total Revenue`, `Avg Rating`) + ফ্র্যাঞ্চাইজি পারফরম্যান্স ও রয়্যালটি গ্রিড + মাসিক বিক্রয় + শীর্ষ ৫ ব্র্যান্ড।
7. **`FranchiseForm.cs`**: ফ্র্যাঞ্চাইজি তৈরি, এডিট, কমিশন % সেট এবং Activate/Deactivate টগল।
8. **`AdminUserForm.cs`**: নতুন ফ্র্যাঞ্চাইজি অ্যাডমিন তৈরি, নির্দিষ্ট শাখার সাথে যুক্ত করা ও সক্রিয়/নিষ্ক্রিয় করা।
9. **`BrandForm.cs`**: `Car` ও `Bike`-এর ব্র্যান্ড যোগ ও এডিট।

### Franchise Admin ফর্ম (`/` ও `Forms/Admin/`)
10. **`AdminDashboard.cs`**: নিজস্ব শাখার ৫টি KPI কার্ড + মাসিক বিক্রয় ও নিজ শাখার সেরা ব্র্যান্ড।
11. **`VehicleForm.cs`**: নিজের শাখার গাড়ি/বাইক যোগ, এডিট, ছবি ব্রাউজ (`OpenFileDialog`), স্ট্যাটাস পরিবর্তন (`Available`/`Reserved`/`Sold`) ও সফট-ডিলিট।
12. **`OrderManageForm.cs`**: উপরে অর্ডার ও অর্ডার আইটেম স্প্লিট গ্রিড (`Pending` → `Confirmed` → `Delivered` / `Cancelled` আপডেট), এবং নিচে কাস্টমার রিভিউ গ্রিড + অফিশিয়াল রিপ্লাই ও Hide/Show মডারেশন।

### Customer ফর্ম ও পপআপ (`Forms/Customer/`)
13. **`BrowseForm.cs`**: ১১টি ফিল্টার, ৬টি সর্টিং অপশন, `Reset`, মোট গাড়ির সংখ্যা, `View Details` ও `Add to Cart`।
14. **`VehicleDetailForm.cs`** (পপআপ): গাড়ির ছবি, সব টেকনিক্যাল স্পেসিফিকেশন, শোরুমের নাম/শহর/ফোন, গড় রেটিং, রিভিউ গ্রিড এবং `Add to Cart`।
15. **`CartForm.cs`**: কার্টে থাকা গাড়ি, মোট মূল্য (BDT), আইটেম রিমুভ ও `Proceed to Checkout`।
16. **`CheckoutForm.cs`** (পপআপ): মোট আইটেম ও টাকার হিসাব, ডেলিভারি ঠিকানা, ৫টি পেমেন্ট রেডিও বাটন (`COD`, `BankTransfer`, `Card`, `bKash`, `Nagad`) এবং `Place Order`।
17. **`MyOrdersForm.cs`**: নিজের অর্ডারের তালিকা, নিচে অর্ডারের গাড়িগুলো এবং `Write / Edit Review for Selected Vehicle` বাটন।
18. **`ReviewForm.cs`** (পপআপ): ১–৫ স্টার রেটিং, ৫০০ অক্ষরের কমেন্ট, `Submit Review`, `Delete Review` ও `Close`।

### রিপোর্ট ফর্ম (`Forms/Reports/`)
19. **`ReportViewerForm.cs`**: রিপোর্টের ধরন নির্বাচন (৬ ধরনের রিপোর্ট), তারিখ ফিল্টার (`From Date` – `To Date`), `Generate` বাটন এবং `Export CSV` দিয়ে কম্পিউটারে এক্সেল-উপযোগী `.csv` ফাইল সেভ করা।

---

## ১৩. UI কালার থিম ও রেসপনসিভ ডিজাইন সিস্টেম

পুরো প্রজেক্টে পেশাদার কর্পোরেট লুক বজায় রাখতে **`Helpers/Theme.cs`**-এ মাত্র **৩টি ব্র্যান্ড কালার + সাদা** ব্যবহার করা হয়েছে:

| ডিজাইন উপাদান | রঙ | হেক্স কোড | ব্যবহার |
|---|---|---|---|
| **Primary (নেভি ব্লু)** | গাঢ় নীল | `#1E3A5F` | হেডার বার, গ্রিড হেডার, লগইন বাম প্যানেল, সেকেন্ডারি বাটন ও লেখার রঙ |
| **Accent (অরেঞ্জ)** | কমলা | `#F28C28` | প্রাইমারি অ্যাকশন বাটন (Login, Save, Checkout, Generate), সিলেক্টেড সারি ও অ্যাক্সেন্ট স্ট্রাইপ |
| **Background (হালকা ধূসর)** | লাইট গ্রে | `#F4F6F8` | সব ফর্ম ও ড্যাশবোর্ডের ব্যাকগ্রাউন্ড এবং গ্রিডের বিকল্প সারি |
| **White (সাদা)** | সাদা | `#FFFFFF` | কার্ড প্যানেল, টেক্সটবক্স, গ্রিডের মূল সারি এবং নেভি/অরেঞ্জের ওপরের লেখা |
| **Error Text (ব্যতিক্রম)** | গাঢ় লাল | `#B42318` | শুধুমাত্র ডাটাবেস/ভ্যালিডেশন এরর মেসেজ বোঝাতে |

### রেসপনসিভ লেআউট কৌশল:
- **কোনো ফিক্সড `(X, Y)` ওভারল্যাপ নয়**: সব ড্যাশবোর্ড, ম্যানেজমেন্ট ফর্ম এবং পপআপে `Dock = Top / Bottom / Fill`, `TableLayoutPanel` এবং `FlowLayoutPanel (AutoSizeMode.GrowAndShrink)` ব্যবহার করা হয়েছে। ফলে উইন্ডো ছোট-বড় করলে বা হাই-DPI (`125%` / `150%`) ডিসপ্লেতেও কোনো বাটন বা লেখা কেটে যায় না।
- **মডাল পপআপে `ClientSize` ও `AutoScroll`**: প্রতিটি পপআপে টাইটেল বারের উচ্চতা বাদ দিয়ে সঠিক `ClientSize` দেওয়া হয়েছে এবং `3px` অরেঞ্জ অ্যাক্সেন্ট স্ট্রাইপযুক্ত হেডার ব্যবহার করা হয়েছে।

---

## ১৪. বাংলাদেশি ডেমো ডাটা ও ইউজার লগইন তথ্য

অ্যাপ্লিকেশন প্রথমবার চালু হলেই `DatabaseSeeder.cs` এবং `CarBikeFranchiseDB.sql` নিচের বাংলাদেশি ডেমো ডাটাগুলো স্বয়ংক্রিয়ভাবে প্রস্তুত করে:

### ১৪.১ ডেমো লগইন অ্যাকাউন্ট (PBKDF2-SHA256 হ্যাশসহ)

| রোল | নাম | ইমেইল | পাসওয়ার্ড | ফোন | শাখা |
|---|---|---|---|---|---|
| **SuperAdmin** | Tanvir Ahmed (CEO) | `ceo@autohub.com` | `Admin@123` | `01711-000001` | পুরো কোম্পানি |
| **Admin** | Karim Hossain | `karim@autohub.com` | `Admin@123` | `01711-000002` | AutoHub Dhaka |
| **Admin** | Salam Uddin | `salam@autohub.com` | `Admin@123` | `01811-000003` | AutoHub Chattogram |
| **Admin** | Mahmudul Hasan | `mahmud@autohub.com` | `Admin@123` | `01911-000004` | AutoHub Sylhet |
| **Customer** | Nusrat Jahan | `nusrat@mail.com` | `Customer@123` | `01712-556677` | — |
| **Customer** | Rafiqul Islam | `rafiq@mail.com` | `Customer@123` | `01812-667788` | — |

### ১৪.২ শাখা, ব্র্যান্ড ও গাড়ি/বাইকের তালিকা
- **৩টি ফ্র্যাঞ্চাইজি**: `AutoHub Dhaka` (গুলশান-২, ৫% কমিশন), `AutoHub Chattogram` (জিইসি সার্কেল, ৬% কমিশন), `AutoHub Sylhet` (জিন্দাবাজার, ৫.৫% কমিশন)।
- **৮টি ব্র্যান্ড**: গাড়ি (`Toyota`, `Honda`, `Nissan`, `Mitsubishi`) ও বাইক (`Yamaha`, `Suzuki`, `Bajaj`, `TVS`)।
- **১০টি গাড়ি/বাইক**: ৮টি `Available` (যেমন `Toyota Corolla Axio`, `Toyota Premio F-EX`, `Yamaha R15 V4`, `Bajaj Pulsar N160`, `Honda Vezel Hybrid`, `Suzuki Gixxer SF 155`, `Nissan X-Trail Hybrid`, `TVS Apache RTR 160 4V`) এবং ২টি ঐতিহাসিক `Sold` ইউনিট (`Toyota Allion A15` ও `Yamaha FZ-S V3 ABS` — যাদের ডেলিভারড অর্ডার, `BankTransfer`/`bKash` পেমেন্ট ও কাস্টমার রিভিউ আগে থেকেই সেট করা আছে)।

---

## ১৫. প্রজেক্ট সেটআপ ও রান করার সম্পূর্ণ নির্দেশিকা

### ধাপ ১: SSMS-এ ডাটাবেস তৈরি করা
১. **SQL Server Management Studio (SSMS)** ওপেন করুন এবং আপনার লোকাল SQL Server ইনস্ট্যান্সে (`localhost` বা `.`) **Windows Authentication** দিয়ে কানেক্ট করুন।
২. `Database/CarBikeFranchiseDB.sql` ফাইলটি ওপেন করে **Execute (F5)** চাপুন।
৩. বাম পাশে **Databases** রিফ্রেশ করে নিশ্চিত হন যে `CarBikeFranchiseDB` এবং তার ভেতরে ১০টি টেবিল তৈরি হয়েছে।

### ধাপ ২: কানেকশন স্ট্রিং যাচাই (`appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarBikeFranchiseDB;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```
*(আপনার SQL Server-এর নাম ভিন্ন হলে যেমন `localhost\SQLEXPRESS`, শুধু `Server=` অংশটি পরিবর্তন করবেন।)*

### ধাপ ৩: প্রজেক্ট রান ও কানেকশন টেস্ট
১. **Visual Studio**-তে `Car & Bike Reselling.slnx` খুলে **`F5`** চাপুন, অথবা টার্মিনালে প্রজেক্ট ফোল্ডারের ভেতর গিয়ে চালান:
   ```powershell
   dotnet restore
   dotnet build
   dotnet run
   ```
২. লগইন স্ক্রিন এলে নিচের বাম দিকে **"Test Database Connection"** লিংকে ক্লিক করে **"Test Connection"** বাটন চাপুন এবং নিশ্চিত হন `Status: CONNECTED (CarBikeFranchiseDB)` দেখাচ্ছে।
৩. এরপর ডেমো অ্যাকাউন্ট দিয়ে লগইন করে প্রতিটি মডিউল ব্যবহার করুন।

### ধাপ ৪: ডাটাবেস ব্যাকআপ ও রিস্টোর (SSMS / T-SQL)

ডাটাবেসের নিরাপত্তা ও পরীক্ষার আগে ব্যাকআপ রাখতে SSMS-এ নিচের স্ক্রিপ্ট ব্যবহার করতে পারেন:

```sql
-- সম্পূর্ণ ডাটাবেস ব্যাকআপ নেওয়ার কোড
BACKUP DATABASE CarBikeFranchiseDB
TO DISK = N'C:\Backups\CarBikeFranchiseDB_Full.bak'
WITH FORMAT, INIT, NAME = N'CarBikeFranchiseDB Full Backup';
GO

-- ব্যাকআপ থেকে ডাটাবেস রিস্টোর করার কোড
USE master;
ALTER DATABASE CarBikeFranchiseDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE CarBikeFranchiseDB
FROM DISK = N'C:\Backups\CarBikeFranchiseDB_Full.bak'
WITH REPLACE;
ALTER DATABASE CarBikeFranchiseDB SET MULTI_USER;
GO
```

### ১৫.১ প্রজেক্ট পরীক্ষা করার পূর্ণ চেকলিস্ট (Testing Checklist)

| পরীক্ষার নাম | কী করবেন | প্রত্যাশিত ফলাফল |
|---|---|---|
| **DB কানেকশন টেস্ট** | Login স্ক্রিন → **Test Database Connection** → **Test Connection** | `CONNECTED (CarBikeFranchiseDB)` দেখাবে |
| **অ্যাকাউন্ট লকআউট টেস্ট** | একটি বৈধ ইমেইলে পরপর ৫ বার ভুল পাসওয়ার্ড দিন | ৫ম বারে অ্যাকাউন্ট ১৫ মিনিটের জন্য লক হবে |
| **নতুন ক্রেতা রেজিস্ট্রেশন** | **New Customer? Register Here** → ফর্ম পূরণ → **Register** | PBKDF2 হ্যাশসহ নতুন ক্রেতা তৈরি হবে ও লগইন করা যাবে |
| **SuperAdmin শাখা ও অ্যাডমিন** | `ceo@autohub.com` দিয়ে ঢুকে নতুন ফ্র্যাঞ্চাইজি ও অ্যাডমিন বানান | নতুন অ্যাডমিন শুধু তার নিজের শাখার তথ্যই দেখতে পাবেন |
| **Admin শাখা আইসোলেশন** | `karim@autohub.com` দিয়ে ঢুকে **Manage Vehicles** খুলুন | শুধুমাত্র AutoHub Dhaka-র গাড়ি দেখাবে |
| **ফিল্টার ও ডুপ্লিকেট প্রতিরোধ** | `nusrat@mail.com` দিয়ে ফিল্টার করে গাড়ি কার্টে যোগ করুন | প্রথমবার যোগ হবে; দ্বিতীয়বার একই গাড়ি যোগ করতে দেবে না |
| **ট্রানজেকশনাল চেকআউট** | **My Cart** → **Proceed to Checkout** → `bKash` → **Place Order** | অর্ডার ও পেমেন্ট (`Paid`) তৈরি হয়ে গাড়ি `Sold` হবে |
| **ডেলিভারি-গেটেড রিভিউ** | `Pending` বনাম `Delivered` অর্ডারে রিভিউ দেওয়ার চেষ্টা করুন | শুধু `Delivered` অর্ডারের গাড়িতে রিভিউ সেভ হবে |
| **CSV রিপোর্ট এক্সপোর্ট** | Admin/SuperAdmin → **Reports (CSV)** → **Generate** → **Export CSV** | সম্পূর্ণ রিপোর্ট `.csv` ফাইলে সেভ হবে |

---

## ১৬. সাধারণ সমস্যা ও সমাধান (Troubleshooting)

| সমস্যা / এরর | কারণ | সমাধান |
|---|---|---|
| **`The file is locked by: "Car & Bike Reselling (PID)"`** | অ্যাপের একটি উইন্ডো আগে থেকেই চালু আছে তাই `dotnet build` নতুন `.exe` কপি করতে পারছে না। | খোলা অ্যাপ উইন্ডোটি বন্ধ করুন অথবা Git Bash-এ `taskkill //F //IM "Car & Bike Reselling.exe"` চালিয়ে আবার `dotnet run` দিন। |
| **`An Application Control policy has blocked this file (0x800711C7)`** | Windows 11-এর Smart App Control বা WDAC পলিসি লোকাল unsigned `.exe`/`.dll` রান করতে বাধা দিচ্ছে। | **Visual Studio** দিয়ে প্রজেক্ট (`Car & Bike Reselling.slnx`) খুলে **`F5`** চেপে রান করুন অথবা Windows Security থেকে Smart App Control সেটিংস যাচাই করুন। |
| **SQL Error `4060`** | `CarBikeFranchiseDB` ডাটাবেস এখনো তৈরি হয়নি। | SSMS-এ `Database/CarBikeFranchiseDB.sql` স্ক্রিপ্টটি রান করুন। |
| **SQL Error `-1`, `2`, বা `53`** | SQL Server সার্ভিস বন্ধ আছে অথবা `appsettings.json`-এ `Server=` নাম ভুল। | SSMS বা Windows Services (`services.msc`) থেকে সঠিক ইনস্ট্যান্স নাম দেখে `appsettings.json` আপডেট করুন। |
| **SQL Error `18456`** | SQL Server লগইন পারমিশন নেই। | `Integrated Security=True` অথবা সঠিক ইউজার পারমিশন নিশ্চিত করুন। |

---

## ১৭. ভিভা ও প্রেজেন্টেশনের জন্য গুরুত্বপূর্ণ প্রশ্নোত্তর

**প্রশ্ন ১: এই প্রজেক্টে পাসওয়ার্ড কীভাবে নিরাপদ রাখা হয়েছে?**
> উত্তর: আমরা কখনোই প্লেইন-টেক্সট পাসওয়ার্ড ডাটাবেসে রাখি না। `Helpers/PasswordHasher.cs`-এ ১৬-বাইট র‍্যান্ডম সল্টসহ **PBKDF2-SHA256** (`100,000` ইটারেশন) ব্যবহার করা হয়েছে এবং যাচাইয়ের সময় `CryptographicOperations.FixedTimeEquals` ব্যবহার করা হয়।

**প্রশ্ন ২: দুজন কাস্টমার একসাথে একই গাড়ি অর্ডার করলে কী হবে?**
> উত্তর: যেহেতু প্রতিটি গাড়ির `Quantity = 1`, তাই `dbo.sp_Checkout` স্টোরড প্রসিডিউরের ভেতর `UPDLOCK, HOLDLOCK` রো-লকিংসহ SQL ট্রানজেকশন ব্যবহার করা হয়েছে। প্রথম ক্রেতার অর্ডার সফল হওয়ার পর গাড়িটির স্ট্যাটাস `Sold` হয়ে যায়; দ্বিতীয় ক্রেতার ক্ষেত্রে SQL Server `50001` এরর থ্রো করে, যা `OrderService` ধরে স্বয়ংক্রিয়ভাবে দ্বিতীয় ক্রেতার কার্ট থেকে গাড়িটি সরিয়ে দেয়।

**প্রশ্ন ৩: একজন ফ্র্যাঞ্চাইজি Admin কি অন্য শাখার গাড়ি বা অর্ডার দেখতে/এডিট করতে পারেন?**
> উত্তর: না। শুধু UI-তে নয়, বরং বিজনেস লেয়ার (`VehicleService`, `OrderService`, `ReportService`) এবং রিপোজিটরি লেয়ারে `Session.CurrentUser.FranchiseId` দিয়ে `WHERE FranchiseId = @FranchiseId` শর্ত আরোপ করা হয়েছে।

**প্রশ্ন ৪: কাস্টমার অর্ডার ক্যান্সেল বা অ্যাডমিন অর্ডার Cancel করলে গাড়ির স্ট্যাটাস কী হয়?**
> উত্তর: `OrderRepository.UpdateOrderStatus()` একটি SQL ট্রানজেকশনের মাধ্যমে অর্ডার `Cancelled` করলে ওই অর্ডারের গাড়িগুলোর স্ট্যাটাস পুনরায় `Available` করে দেয় এবং পেমেন্ট স্ট্যাটাস `Refunded` বা `Failed` হিসেবে আপডেট করে।

**প্রশ্ন ৫: যেকোনো কাস্টমার কি যেকোনো গাড়িতে রিভিউ দিতে পারবেন?**
> উত্তর: না। `ReviewService.CanCustomerReview()` এবং `ReviewRepository.HasDeliveredOrderForVehicle()` যাচাই করে দেখে কাস্টমার ওই গাড়িটি কিনেছেন কি না এবং অর্ডারটির স্ট্যাটাস `Delivered` হয়েছে কি না। শুধুমাত্র ডেলিভারি সম্পন্ন হলেই রিভিউ দেওয়া যায়।

**প্রশ্ন ৬: যদি একজন কাস্টমারের কার্টে দুইটি ভিন্ন ফ্র্যাঞ্চাইজির গাড়ি থাকে এবং তিনি একসাথে Checkout করেন, তাহলে কী হবে?**
> উত্তর: আমাদের ডাটাবেসের নিয়ম অনুযায়ী প্রতিটি `Order` একটি নির্দিষ্ট `FranchiseId`-এর অধীনে থাকে। তাই `OrderService.CheckoutAllCartFranchises()` প্রথমে কার্টের আইটেমগুলোকে `FranchiseId` অনুযায়ী ভাগ করে এবং প্রতিটি ফ্র্যাঞ্চাইজির জন্য আলাদাভাবে `dbo.sp_Checkout` চালায়। ফলে কাস্টমারের কাছে সবগুলো অর্ডার নম্বর (`#Order1, #Order2`) কনফার্মেশন পপআপে দেখায়।

**প্রশ্ন ৭: অ্যাপ্লিকেশন চালু হওয়ার সময় ডেমো ইউজাররা কীভাবে তৈরি হয়? কোডে কি পাসওয়ার্ড প্লেইন-টেক্সট রাখা হয়েছে?**
> উত্তর: `Program.cs` থেকে `DatabaseSeeder.EnsureDemoUsersSeeded()` কল হয়। এটি কোডের ভেতর থাকা ডেমো পাসওয়ার্ডকে `PasswordHasher.HashPassword()` দিয়ে র‍্যান্ডম ১৬-বাইট সল্টযুক্ত PBKDF2-SHA256 হ্যাশে রূপান্তর করে তারপর `dbo.Users` টেবিলে সংরক্ষণ করে—ডাটাবেসে কখনোই প্লেইন-টেক্সট পাসওয়ার্ড সংরক্ষণ করা হয় না।

**প্রশ্ন ৮: এই প্রজেক্টে SQL Injection আটকানো হয়েছে কীভাবে?**
> উত্তর: `DAL/DbHelper.cs` এবং ৮টি রিপোজিটরি ক্লাসের কোথাও ইউজারের ইনপুট সরাসরি স্ট্রিং জোড়া লাগিয়ে (`+`) SQL কুয়েরিতে বসানো হয়নি। সব কুয়েরি `SqlParameter` দিয়ে প্যারামিটারাইজ করা হয়েছে অথবা স্টোরড প্রসিডিউর (`dbo.sp_Checkout`) দিয়ে চালানো হয়েছে।

**প্রশ্ন ৯: `Theme.cs` ব্যবহার করার সুবিধা কী?**
> উত্তর: সব ফর্ম ও পপআপে আলাদা আলাদা রঙ ও ফন্ট কোড না লিখে কেন্দ্রীয়ভাবে `Theme.ApplyTheme(this)` কল করা হয়েছে। এতে পুরো প্রজেক্টে একই নেভি (`#1E3A5F`), অরেঞ্জ (`#F28C28`), হালকা ধূসর (`#F4F6F8`) ও সাদা (`#FFFFFF`) কালার প্যালেট, ফ্ল্যাট বাটন এবং হাই-DPI-নিরাপদ লেআউট নিশ্চিত হয়েছে।

**প্রশ্ন ১০: ভবিষ্যতে এই প্রজেক্টে নতুন কোনো মডিউল (যেমন: কিস্তি/EMI বা সার্ভিসিং) যোগ করতে চাইলে কোথায় কাজ করতে হবে?**
> উত্তর: ৩-স্তর আর্কিটেকচারের কারণে কাজটি খুব সহজ: (১) `Database/CarBikeFranchiseDB.sql`-এ নতুন টেবিল যোগ, (২) `Models/`-এ মডেল ক্লাস তৈরি, (৩) `DAL/Repositories/`-এ SQL অপারেশন লেখা, (৪) `BLL/Services/`-এ বিজনেস লজিক ও রোল চেক যোগ এবং (৫) `Forms/`-এ UI ফর্ম তৈরি করে `MainContainer.cs`-এর মেনুতে যুক্ত করা।

---

## ১৮. বাটন-টু-ডাটাবেস সম্পূর্ণ ট্রেস ম্যাপ ও নেভিগেশন ডায়াগ্রাম

যেকোনো নতুন ডেভেলপার যেন একটি বাটন ক্লিক করার সাথে সাথেই বুঝে ফেলতে পারেন **কোডটি ঠিক কোন-কোন ফাইল ঘুরে SQL Server-এ যাচ্ছে**, তার পূর্ণ তালিকা নিচে দেওয়া হলো:

### ১৮.১ কোন বাটনে ক্লিক করলে কোন ফাইলের পর কোন ফাইল চলে?

| ফর্ম ও বাটন | ১ম ধাপ (Form মেথড) | ২য় ধাপ (BLL সার্ভিস) | ৩য় ধাপ (DAL / Helper) | ৪র্থ ধাপ (SQL টেবিল / SP) |
|---|---|---|---|---|
| `Login` → **Login** | `btnLogin_Click` | `AuthService.Login()` | `PasswordHasher` + `UserRepository.GetByEmail()` | `dbo.Users` (পড়ে & লকআউট আপডেট) |
| `Login` → **Test Database Connection** | `lnkTestDb_LinkClicked` | — (ডায়াগনস্টিক) | `DatabaseTestForm` → `DbHelper.TestConnection()` | `SELECT DB_NAME()` |
| `RegisterForm` → **Register** | `btnRegister.Click` | `AuthService.RegisterCustomer()` | `PasswordHasher` + `UserRepository.CreateUser()` | `dbo.Users` (`INSERT`) |
| `ProfileForm` → **Save Profile** | `btnSaveProfile.Click` | `AuthService.UpdateProfile()` | `UserRepository.UpdateProfile()` | `dbo.Users` (`UPDATE`) |
| `ProfileForm` → **Change Password** | `btnChangePwd.Click` | `AuthService.ChangePassword()` | `PasswordHasher` + `UserRepository.UpdatePassword()` | `dbo.Users` (`UPDATE`) |
| `FranchiseForm` → **Save Franchise** | `Save()` | `FranchiseService.SaveFranchise()` | `FranchiseRepository.Insert()` / `Update()` | `dbo.Franchises` |
| `AdminUserForm` → **Create Admin** | `CreateAdmin()` | `AuthService.CreateFranchiseAdmin()` | `PasswordHasher` + `UserRepository.CreateUser()` | `dbo.Users` (`Role='Admin'`) |
| `BrandForm` → **Save Brand** | `btnSave.Click` | `BrandService.SaveBrand()` | `BrandRepository.Insert()` / `Update()` | `dbo.Brands` |
| `VehicleForm` → **Save Vehicle** | `Save()` | `VehicleService.SaveVehicle()` | `VehicleRepository.Insert()` / `Update()` | `dbo.Vehicles` (`FranchiseId` লকড) |
| `VehicleForm` → **Delete (Soft)** | `SoftDelete()` | `VehicleService.DeleteVehicle()` | `VehicleRepository.SoftDelete()` | `dbo.Vehicles` (`IsActive = 0`) |
| `BrowseForm` → **Apply Filters** | `ApplyFilters()` | `VehicleService.SearchAvailable()` | `VehicleRepository.SearchAvailable()` | `Vehicles + Brands + Franchises + Reviews` |
| `BrowseForm` / `VehicleDetailForm` → **Add to Cart** | `AddSelectedToCart()` | `CartService.AddToCart()` | `CartRepository.AddToCart()` | `dbo.Carts`, `dbo.CartItems` |
| `CartForm` → **Remove Selected** | `btnRemove.Click` | `CartService.RemoveItem()` | `CartRepository.RemoveCartItem()` | `dbo.CartItems` (`DELETE`) |
| `CheckoutForm` → **Place Order** | `PlaceOrder()` | `OrderService.CheckoutAllCartFranchises()` | `OrderRepository.CheckoutFranchise()` | `dbo.sp_Checkout` (`Orders`, `OrderItems`, `Payments`, `Vehicles`, `CartItems`) |
| `OrderManageForm` → **Update Order Status** | `UpdateOrderStatus()` | `OrderService.UpdateStatus()` | `OrderRepository.UpdateOrderStatus()` | `dbo.Orders`, `dbo.Payments`, `dbo.Vehicles` |
| `OrderManageForm` → **Post Reply** / **Hide-Show** | `btnReply.Click` / `btnToggleVis.Click` | `ReviewService.ReplyToReview()` / `SetVisibility()` | `ReviewRepository.SetAdminReply()` / `SetVisibility()` | `dbo.Reviews` (`UPDATE`) |
| `MyOrdersForm` → **Write / Edit Review** → `ReviewForm` | `OpenReview()` → `btnSubmit.Click` | `ReviewService.CanCustomerReview()` → `SaveReview()` | `ReviewRepository.HasDeliveredOrderForVehicle()` → `UpsertReview()` | `dbo.Orders`, `dbo.OrderItems`, `dbo.Reviews` |
| `ReportViewerForm` → **Generate** / **Export CSV** | `LoadReport()` / `ExportCsv()` | `ReportService.GetReport()` | `ReportRepository.Get*Report()` | `Orders`, `Vehicles`, `Users`, `Reviews`, `Franchises` |

### ১৮.২ সম্পূর্ণ স্ক্রিন নেভিগেশন ম্যাপ (Navigation Flow)

```mermaid
flowchart TD
    Start(["Program.cs -> Login.cs"]) -->|"Test Database Connection"| DBTest["DatabaseTestForm"]
    Start -->|"New Customer? Register Here"| Reg["RegisterForm"]
    Start -->|"সঠিক লগইন"| Main["MainContainer.cs"]

    Main -->|"টপ বার: Profile"| Prof["ProfileForm"]
    Main -->|"টপ বার: Logout"| Start

    Main -->|"SuperAdmin মেনু"| SA1["SADashboardForm"]
    Main -->|"SuperAdmin মেনু"| SA2["FranchiseForm"]
    Main -->|"SuperAdmin মেনু"| SA3["AdminUserForm"]
    Main -->|"SuperAdmin মেনু"| SA4["BrandForm"]

    Main -->|"Admin মেনু"| AD1["AdminDashboard"]
    Main -->|"Admin মেনু"| AD2["VehicleForm"]
    Main -->|"SuperAdmin / Admin মেনু"| AD3["OrderManageForm"]
    Main -->|"SuperAdmin / Admin মেনু"| RP1["ReportViewerForm"]

    Main -->|"সকল রোল মেনু"| CU1["BrowseForm"]
    CU1 -->|"View Details / Double Click"| CU2["VehicleDetailForm"]
    Main -->|"Customer মেনু"| CU3["CartForm"]
    CU3 -->|"Proceed to Checkout"| CU4["CheckoutForm"]
    Main -->|"Customer মেনু"| CU5["MyOrdersForm"]
    CU5 -->|"Write / Edit Review"| CU6["ReviewForm"]
```

### ১৮.৩ ডোমেইন মডেল ক্লাস সম্পর্ক (`Models/*.cs`)

```mermaid
classDiagram
    class Franchise {
        +int FranchiseId
        +string Name
        +string City
        +decimal CommissionPct
        +bool IsActive
    }
    class User {
        +int UserId
        +string FullName
        +string Email
        +string Role
        +int? FranchiseId
        +int FailedLoginAttempts
        +DateTime? LockoutEnd
    }
    class Brand {
        +int BrandId
        +string BrandName
        +string VehicleType
    }
    class Vehicle {
        +int VehicleId
        +int FranchiseId
        +int BrandId
        +string VehicleType
        +string Model
        +decimal Price
        +string RegistrationNo
        +string Status
        +bool IsActive
    }
    class Order {
        +int OrderId
        +int CustomerId
        +int FranchiseId
        +decimal TotalAmount
        +string Status
    }
    class OrderItem {
        +int OrderItemId
        +int OrderId
        +int VehicleId
        +decimal UnitPrice
    }
    class Payment {
        +int PaymentId
        +int OrderId
        +string Method
        +decimal Amount
        +string Status
    }
    class Review {
        +int ReviewId
        +int VehicleId
        +int CustomerId
        +byte Rating
        +string? Comment
        +string? AdminReply
        +bool IsVisible
    }

    Franchise "1" --> "*" User : FranchiseId
    Franchise "1" --> "*" Vehicle : FranchiseId
    Brand "1" --> "*" Vehicle : BrandId
    User "1" --> "*" Order : CustomerId
    Order "1" --> "*" OrderItem : OrderId
    Order "1" --> "1" Payment : OrderId
    Vehicle "1" --> "*" Review : VehicleId
```
