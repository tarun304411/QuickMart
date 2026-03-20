# QuickMart

QuickMart is a modern, responsive ASP.NET Core MVC web application for managing a grocery store. It features a dashboard for real-time insights, product catalog, a seamless shopping cart experience, and user authentication.

## ✨ Features

- **Store Dashboard**: Visual representation of sales, inventory, and KPIs.
- **Product Management**: Browse through a wide variety of grocery items with categorized stock levels.
- **Shopping Cart**: Dynamic cart management for effortless grocery shopping.
- **Order Processing**: Streamlined workflow from cart to order confirmation.
- **User Authentication**: Secure Login and Signup functionality.
- **Responsive Design**: Optimized for all screen sizes with modern aesthetics.

## 🛠️ Technology Stack

- **Frontend**: HTML5, CSS3, Vanilla JavaScript, Bootstrap 5.
- **Backend**: ASP.NET Core 9.0 (MVC).
- **Data Persistence**: In-memory JSON-based storage using `app_data.json`.
- **Styling**: Custom CSS with futuristic, clean aesthetics.

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) or [VS Code](https://code.visualstudio.com/)

### Local Setup

1. **Clone the repository**:
   ```powershell
   git clone https://github.com/tarun304411/QuickMart.git
   cd QuickMart
   ```

2. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```

4. **Access the application**:
   Open your browser and navigate to `https://localhost:7081` (or the port specified in your console).

## 📊 Project Structure

- `Controllers/`: Contains the logic for handling requests and managing views.
- `Models/`: Data structures representing the core entities (Product, Order, User, etc.).
- `Views/`: Razor components for rendering the UI.
- `wwwroot/`: Static assets (CSS, JS, Images).
- `app_data.json`: Local data store for project information.

## 🤝 Contributing

We welcome contributions! Please feel free to fork the repository and submit pull requests.

## 📄 License

This project is licensed under the MIT License.
