# SpareX

SpareX is a beginner-friendly ASP.NET Core MVC catalog for car parts and maintenance products. It uses .NET 8, ASP.NET Core Identity, Entity Framework Core, SQL Server LocalDB, Bootstrap, CSS, and plain JavaScript.

## Open and run in Visual Studio 2022

1. Open `SpareX.sln` in Visual Studio Community 2022.
2. Confirm the NuGet packages restore. If your environment is offline, restore the packages when NuGet access is available.
3. Make sure SQL Server Express LocalDB is installed. The configured instance is `(localdb)\MSSQLLocalDB`.
4. Select the `https` or `http` launch profile and run the project. At startup, the app applies its EF Core migration, creates the database, and seeds the two roles, sample catalog data, and the admin account.

The connection string is in `appsettings.json`. The development admin credentials are in `appsettings.Development.json`:

- Email: `admin@sparex.local`
- Password: `SpareXAdmin123!`

Change the development password before sharing a non-classroom deployment. The sample credential is intended only for this local project.

## Sharing the project with another PC

The share ZIP contains the editable source, solution, migrations, and project assets. It excludes build output, Visual Studio caches, and the SQL LocalDB database. On the other PC, install Visual Studio 2022 with the .NET 8 workload and SQL Server Express LocalDB, unzip the folder, and open `SpareX.sln`. The app creates a fresh database and seeds its sample products and demo admin the first time it runs. Accounts, products, and categories created in the current PC's LocalDB are stored there and do not travel with the source ZIP. Product image files uploaded into `wwwroot/uploads/products` are part of the project folder and are included when present.

Each person editing a ZIP copy gets a separate version; changes do not sync between PCs automatically. Use a shared Git repository if both people need to exchange ongoing code changes.

## Egyptian prices and sample photos

The catalog displays prices in Egyptian pounds using the `LE` label. Seed values are sample prices for the classroom demo, not live market quotes. Product photos are loaded from their source sites, so the browser needs internet access to show them.

Admins can optionally choose a JPG, PNG, or WebP file (up to 10 MB) from their computer when creating or editing a product. Uploaded images are saved in `wwwroot/uploads/products`; new products without an uploaded photo use the local SpareX placeholder. New categories are saved with the product and remain available in later category lists. Successful add and edit actions show a confirmation popup and return to the catalog, which loads the saved products for both roles.

- Engine oil: [Volubit Lubricants](https://galonoleje.pl/oleje-5w30/65-mazda-original-oil-ultra-5w30-1l-oryginalny-olej-silnikowy-oem-3267025007989.html)
- Air filter: [Prom.ua](https://prom.ua/p1416139845-filtr-vozdushnyj-cerato.html)
- Brake pads: [Automechanika exhibitor listing](https://automechanika.messefrankfurt.com/frankfurt/en/exhibitor-search.detail.html/dongying-baofeng-auto-parts-co-ltd.html)
- Battery: [Made-in-China product listing](https://jujiangpower.en.made-in-china.com/product/bSiQugJVOwUE/China-Jeje-12V-Maintenance-Free-Car-Battery-Cmf-57069-70ah-Beyonix-Sealed-Lead-Acid.html)
- Intake hose: [Oscaro product listing](https://www.oscaro.com/flexible-alimentation-en-air-gates-antk1167-15837913-3401-p)
## Database changes

The initial migration is in `Migrations`. To create another migration after changing a model, use Visual Studio's **Tools > NuGet Package Manager > Package Manager Console**:

```powershell
Add-Migration DescribeYourChange
Update-Database
```

The design-time factory in `Data/ApplicationDbContextFactory.cs` lets EF Core create migrations without starting the website. The app calls `Database.MigrateAsync()` at startup, so it also applies committed migrations when it launches.

## What is included

- Identity Login, Register, and Logout Razor Pages. The Login page offers Admin and User checkboxes; after password verification it confirms the saved account already has the selected role. Registrations receive the `User` role.
- Startup seeding for the `Admin` and `User` roles and one development admin.
- Admin dashboard and user catalog homepage.
- Product list, live search and category filter, details, create, edit, and delete pages, including local product image uploads and persistent new categories.
- Server-side `[Authorize]` and `[Authorize(Roles = "Admin")]` protection.
- Plain JavaScript form checks, no-refresh filtering, and anti-forgery protected no-refresh admin deletion.
- Responsive dark navy and orange theme.

## Manual testing checklist

1. Sign in as the development admin and confirm the dashboard counts and low-stock list appear.
2. Create a product, choose an image file, and select an existing category or choose **Add new category** and enter a name; confirm the product appears in the catalog and the new category remains available in another product form.
3. Edit that product and confirm the changes persist.
4. Use the catalog search and category filter; confirm the cards update without a page reload.
5. Use Quick delete and confirm the product card disappears without a page reload.
6. Register a second account. Confirm it can see the user homepage, list, and details, but does not see admin controls.
7. As the user account, try opening `/Products/Create` directly. Confirm the Access Denied page appears.
8. Try an empty product name, zero price, and negative stock. Confirm the browser prevents invalid values and the server rejects invalid posts.
9. Sign out, then confirm protected pages redirect to Login.

## Two-student work split

- **Student A:** Models, `ApplicationDbContext`, migration, Identity setup, roles, and admin seeding.
- **Student B:** Product controller and views, responsive styling, and JavaScript interactions.
- **Together:** review authorization, run the checklist, and prepare the explanation for the instructor.

## Instructor questions and short answers

1. **What does MVC mean?** Model stores data rules, View renders the page, and Controller handles requests and coordinates the other two.
2. **Why use Identity?** It provides secure password hashing, sign-in cookies, and user management instead of storing plain passwords.
3. **Why check roles in both controllers and views?** Controller authorization protects server actions; view checks only hide controls and are not a security boundary.
4. **What does a migration do?** It records database schema changes so EF Core can create or update the database from the C# model.
5. **How does a new registration get limited access?** The Register page assigns the new account to the `User` role, while CRUD actions require the `Admin` role.
6. **Why include an anti-forgery token in Quick delete?** It helps ensure the state-changing request came from the authenticated SpareX page.
7. **What does JavaScript add here?** It validates a form before submission, filters catalog cards immediately, and deletes an admin-selected product using `fetch`.
