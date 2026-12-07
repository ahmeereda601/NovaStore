# NovaStore — API & Endpoints Documentation

## Overview
NovaStore is built using **ASP.NET Core MVC (.NET 10)** with a three-layer architecture (`Presentation → BusinessLogic → DataAccess`). The application exposes server-rendered MVC endpoints (`GET`), CSRF-protected form endpoints (`POST`), and an AJAX JSON endpoint (`/Cart/Update`) for dynamic cart recalculations.

- **Base URL (Local Development):** `https://localhost:<port>`
- **Authentication:** Cookie-based authentication via ASP.NET Core Identity
- **Authorization Roles:** `Admin` and `User`
- **CSRF Protection:** All `POST` endpoints validate `__RequestVerificationToken` via `[ValidateAntiForgeryToken]`

---

## 1. Home & Storefront (`HomeController`)

| Method | Endpoint | Auth | Parameters | Description & Response |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/` or `/Home/Index` | Public | None | Renders the landing page with featured products (`Featured`) and latest arrivals (`Take(8)`). |
| `GET` | `/Home/Error` | Public | None | Renders the fallback error page for unhandled exceptions. |

---

## 2. Catalogue, Reviews & Favorites (`ShopController`)

| Method | Endpoint | Auth | Parameters / Payload | Description & Response |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Shop` or `/Shop/Index` | Public | **Query:** `category` (string?), `q` (string?), `sort` (`featured`, `price-low`, `price-high`, `name`, `under`, `over`) | Returns the filtered and sorted product catalogue view. |
| `GET` | `/Shop/Details/{id}` | Public | **Route:** `id` (int) | Displays product details, stock status, rating summary, customer reviews, and related products (`Take(4)`). |
| `GET` | `/Shop/Favorites` | Authenticated User | None | Displays the signed-in user's favorite products (redirects to `/Account/Login` if unauthenticated). |
| `POST` | `/Shop/AddFavorite` | Authenticated User | **Form:** `id` (int), `returnUrl` (string?) | Adds a product ID to the user's favorites list and redirects back to `returnUrl`. |
| `POST` | `/Shop/RemoveFavorite` | Authenticated User | **Form:** `id` (int), `returnUrl` (string?) | Removes a product ID from the user's favorites list and redirects back to `returnUrl`. |
| `POST` | `/Shop/AddReview` | Authenticated User | **Form:** `id` (int), `Rating` (int: `1–5`), `Text` (string) | Saves a customer review (one per user per product) and redirects to `/Shop/Details/{id}`. |
| `POST` | `/Shop/Helpful` | Authenticated User | **Form:** `reviewId` (int), `productId` (int) | Registers a helpful vote on a customer review (one vote per user per review). |

---

## 3. Shopping Cart & AJAX JSON Endpoint (`CartController`)

| Method | Endpoint | Auth | Parameters / Payload | Description & Response |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Cart` or `/Cart/Index` | Public / User | None | Synchronizes session/DB cart and renders the shopping bag view. |
| `POST` | `/Cart/Add` | Public / User | **Form:** `id` (int), `quantity` (int, default `1`), `returnUrl` (string?) | Clamps quantity to available `Stock`, adds item to cart (Session + SQL Server if signed in), and redirects. |
| `POST` | `/Cart/Update` | Public / User | **Form:** `id` (int), `quantity` (int)<br>**Header (Optional):** `Accept: application/json` | Updates item quantity.<br>• **JSON Response (`200 OK`):** `{ "id", "quantity", "lineTotal", "subtotal", "shipping", "total", "cartQuantity" }`<br>• **JSON Error (`400`/`404`):** `{ "message", "quantity" }`<br>• **Standard Request:** Redirects to `/Cart/Index`. |
| `POST` | `/Cart/Remove` | Public / User | **Form:** `id` (int) | Removes the specified product from the active cart and redirects to `/Cart/Index`. |

---

## 4. Checkout & Order Confirmation (`CheckoutController`)

| Method | Endpoint | Auth | Parameters / Payload | Description & Response |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Checkout` or `/Checkout/Index` | Public / User | None | Renders the checkout form and order summary (redirects to `/Cart` if cart is empty). |
| `POST` | `/Checkout` or `/Checkout/Index` | Public / User | **Form (`CheckoutInput`):** `FullName`, `Email`, `Phone`, `ShippingAddress`, `City`, `Notes`, `PaymentMethod` | Validates input and stock, generates Order ID (`NV-yyyyMMdd-XXXXXX`), creates order with item snapshots, deducts `Product.Stock`, clears cart, and redirects to `Success`. |
| `GET` | `/Checkout/Success/{id}` | Public / User | **Route:** `id` (string, Order ID) | Displays the order receipt and confirmation details (`404` if order ID is not found). |

---

## 5. Authentication & Customer Profile (`AccountController`)

| Method | Endpoint | Auth | Parameters / Payload | Description & Response |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Account/Register` | Public | None | Renders the customer registration form. |
| `POST` | `/Account/Register` | Public | **Form (`RegisterInput`):** `FullName`, `UserName`, `Email`, `Phone`, `Address`, `City`, `Password`, `ConfirmPassword` | Creates a new Identity user (`User` role), signs in, and redirects to `/Account/Profile`. |
| `GET` | `/Account/Login` | Public | **Query:** `returnUrl` (string?), `accountType` (`User` \| `Admin`, default `User`) | Renders the login view. |
| `POST` | `/Account/Login` | Public | **Form (`LoginInput`):** `UserName`/`Email`, `Password`, `RememberMe`, `AccountType`, `returnUrl` (string?) | Authenticates user credentials and redirects to `/Admin` (for Admins) or `/Account/Profile` (for Users). |
| `POST` | `/Account/Logout` | `[Authorize]` | None | Signs out the current user and redirects to `/Home/Index`. |
| `GET` | `/Account/Profile` | `User` Role | None | Renders the customer profile edit form pre-populated with user data. |
| `POST` | `/Account/Profile` | `User` Role | **Form (`ProfileInput`):** `FullName`, `Email`, `Phone`, `Address`, `City` | Updates customer profile fields in Identity/SQL Server. |
| `GET` | `/Account/MyOrders` | `User` Role | None | Lists historical orders linked to the signed-in user's ID or email. |
| `GET` | `/Account/AccessDenied` | Public | None | Renders the access denied error view for unauthorized role access. |

---

## 6. Store Administration (`AdminController`)

All endpoints in `AdminController` require `[Authorize(Roles = "Admin")]` unless explicitly marked `[AllowAnonymous]`.

| Method | Endpoint | Auth | Parameters / Payload | Description & Response |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Admin/Login` | `[AllowAnonymous]` | **Query:** `returnUrl` (string?) | Redirects to `/Account/Login?accountType=Admin`. |
| `POST` | `/Admin/Logout` | `Admin` Role | None | Signs out the admin session and redirects to `/Home/Index`. |
| `GET` | `/Admin` or `/Admin/Index` | `Admin` Role | None | Renders the admin dashboard with all products and customer orders. |
| `GET` | `/Admin/Details/{id}` | `Admin` Role | **Route:** `id` (int) | Displays detailed product information for administration (`404` if not found). |
| `GET` | `/Admin/Edit/{id?}` | `Admin` Role | **Route:** `id` (int, default `0`) | Renders the product form (`id = 0` for creating a new product; `id > 0` for editing an existing product). |
| `POST` | `/Admin/Edit/{id?}` | `Admin` Role | **Form (`Product`):** `Id`, `Name`, `Category`, `Description`, `DescriptionAr`, `Price`, `OldPrice`, `Image`, `Stock`, `Featured`, `Badge` | Validates category existence and inserts/updates (`Upsert`) the product record. |
| `POST` | `/Admin/Delete/{id}` | `Admin` Role | **Form:** `id` (int) | Deletes a product from the catalogue and redirects to `/Admin/Index`. |
| `GET` | `/Admin/Categories` | `Admin` Role | None | Renders the category management view alongside product counts. |
| `POST` | `/Admin/AddCategory` | `Admin` Role | **Form (`Category`):** `Name`, `Description` | Adds a new unique category and redirects to `/Admin/Categories`. |
| `POST` | `/Admin/EditCategory` | `Admin` Role | **Form (`Category`):** `Id`, `Name`, `Description` | Updates an existing category name/description. |
| `POST` | `/Admin/DeleteCategory` | `Admin` Role | **Form:** `id` (int) | Deletes an empty category (blocked if products are still assigned to it). |
| `POST` | `/Admin/Status` | `Admin` Role | **Form:** `id` (string, Order ID), `status` (`New`, `Processing`, `Shipped`, `Delivered`, `Cancelled`) | Updates an order's fulfilment status and redirects to `/Admin/Index`. |