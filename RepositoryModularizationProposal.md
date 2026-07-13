# Repository Modularization Proposal

## Background

Our current architecture follows a traditional layered approach.

```text
Controller
    ↓
Service
    ↓
Repository
    ↓
Database
```

As the application grows, both the **Service** layer and the **Repository** layer become increasingly large.

Typical examples include:

```text
ProductService
----------------
CreateProduct()
UpdateProduct()
DeleteProduct()
ArchiveProduct()
RestoreProduct()
ImportProducts()
ExportProducts()
GetProduct()
GetProducts()
SearchProducts()
...
```

and

```text
ProductRepository
-----------------
CreateAsync()
UpdateAsync()
DeleteAsync()
ExistsAsync()
GetByIdAsync()
GetBySkuAsync()
GetByNameAsync()
SearchAsync()
GetPagedAsync()
ArchiveAsync()
RestoreAsync()
...
```

Introducing Handlers helps reduce the size of Services, but the Repository often continues to grow and eventually becomes another "God Class".

---

# Current Refactoring

The proposed architecture replaces the Service layer with operation-specific Handlers.

```text
Controller
    ↓
Handler
    ↓
Repository
    ↓
Database
```

Example:

```text
Products
│
├── CreateProduct
│   └── CreateProduct.Handler.cs
│
├── UpdateProduct
│   └── UpdateProduct.Handler.cs
│
├── DeleteProduct
│   └── DeleteProduct.Handler.cs
│
└── GetProducts
    └── GetProducts.Handler.cs
```

This successfully modularizes the application layer.

However, the Repository remains centralized and continues growing over time.

---

# The Problem

Even after introducing Handlers, the Repository still contains every persistence operation for an aggregate.

Example:

```text
ProductRepository
│
├── CreateAsync()
├── UpdateAsync()
├── DeleteAsync()
├── GetByIdAsync()
├── GetPagedAsync()
├── ExistsAsync()
├── SearchAsync()
├── ArchiveAsync()
├── RestoreAsync()
└── ...
```

As new business requirements are added, this file keeps growing.

The question becomes:

> How can we modularize the persistence layer in the same way we modularized the application layer?

---

# Option 1 — Repository Folder per Aggregate

Instead of one large repository, split the repository into operation-specific repository classes while keeping them grouped together.

```text
Products
│
├── Controller
│   └── Products.Controller.cs
│
├── Shared
│
├── ProductRepositories
│   ├── CreateProduct.Repository.cs
│   ├── UpdateProduct.Repository.cs
│   ├── DeleteProduct.Repository.cs
│   ├── GetProductById.Repository.cs
│   └── GetProducts.Repository.cs
│
├── CreateProduct
│   ├── CreateProduct.Handler.cs
│   ├── CreateProduct.Request.cs
│   ├── CreateProduct.Response.cs
│   └── CreateProduct.Validator.cs
│
├── UpdateProduct
│
├── DeleteProduct
│
└── GetProducts
```

### Flow

```text
Controller
    ↓
CreateProductHandler
    ↓
CreateProductRepository
    ↓
Database
```

### Advantages

- Repository logic remains grouped together.
- Easier to discover persistence code.
- Existing Repository abstraction remains.
- Smaller repository classes.
- Lower migration cost for existing projects.

### Disadvantages

- Feature implementation is split across folders.
- Developers switch between Handler and Repository frequently.
- Repository still remains an additional abstraction over EF Core.

---

# Option 2 — Repository per Vertical Slice

Instead of grouping repositories together, place each repository beside its Handler.

```text
Products
│
├── Controller
│
├── Shared
│
├── CreateProduct
│   ├── CreateProduct.Handler.cs
│   ├── CreateProduct.Repository.cs
│   ├── CreateProduct.Request.cs
│   ├── CreateProduct.Response.cs
│   └── CreateProduct.Validator.cs
│
├── UpdateProduct
│   ├── UpdateProduct.Handler.cs
│   ├── UpdateProduct.Repository.cs
│   ├── UpdateProduct.Request.cs
│   └── ...
│
├── DeleteProduct
│   ├── DeleteProduct.Handler.cs
│   ├── DeleteProduct.Repository.cs
│   └── ...
│
└── GetProducts
    ├── GetProducts.Handler.cs
    ├── GetProducts.Repository.cs
    └── ...
```

### Flow

```text
Controller
    ↓
CreateProductHandler
    ↓
CreateProductRepository
    ↓
Database
```

### Advantages

- Complete feature lives in one place.
- Strong Vertical Slice alignment.
- Easier navigation.
- Better feature ownership.
- No large repository classes.

### Disadvantages

- Repository implementations become distributed.
- Shared queries may require extraction.
- Generates more files.

---

# Option 3 — Direct DbContext (Origin Architecture)

Origin removes repositories completely.

The Handler communicates directly with Entity Framework Core.

```text
Products
│
├── Controller / Endpoint
│
├── Shared
│
├── CreateProduct
│   ├── CreateProduct.Handler.cs
│   ├── CreateProduct.Request.cs
│   ├── CreateProduct.Response.cs
│   └── CreateProduct.Validator.cs
│
├── UpdateProduct
│
└── ...
```

### Flow

```text
Controller
    ↓
CreateProductHandler
    ↓
DbContext
    ↓
Database
```

### Advantages

- Eliminates unnecessary abstraction.
- Simpler dependency graph.
- Fewer files.
- Better EF Core integration.
- Maximum feature cohesion.
- Less code to maintain.

### Disadvantages

- Requires the team to be comfortable using DbContext directly.
- Not suitable if organizational standards require a Repository abstraction.

---

# Questions for Discussion

This proposal is intended to explore different approaches to modularizing the persistence layer.


---


Takes away the large code files and splits them into smaller files.
Brings new huge number of files with less code.

And, most importantly, the refactoring process will be a huge effort for existing projects. It will require a lot of time and effort to refactor the existing codebase, as we also have test cases and this will impact our testing strategy. This project is already very large.
