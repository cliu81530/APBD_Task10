# Student Panel – Blazor Assignment 

## How to run

### 1. API (StudentApi)
```bash
cd StudentApi
dotnet run
# Listening on http://localhost:5169
```

### 2. Blazor frontend (BlazorApp)
```bash
cd BlazorApp
dotnet run
# Open the URL shown in the terminal (e.g. http://localhost:5011)
```

Both projects must run at the same time. The Blazor app fetches all data from the API.

---

## Blazor variant: Blazor Web App (Interactive Server)

Created with `dotnet new blazor`. Renders on the server over a persistent WebSocket circuit (SignalR). Chosen because it is the default modern .NET template and requires no extra configuration for server-side state or HttpClient proxying.

State is registered as **Scoped** (one instance per circuit) – never Singleton, which would share state across all users on the server.

---

## Project structure

```
StudentPanel/
├── StudentApi/                  # ASP.NET Core Minimal API
│   ├── Data/InMemoryStore.cs    # In-memory data store
│   ├── Models/                  # StudentDto, CourseDto, StudentCourseDto,
│   │                            # CreateStudentRequest, AssignCourseRequest
│   └── Program.cs               # All 5 endpoints + CORS
│
└── BlazorApp/                   # Blazor Web App
    ├── Components/
    │   ├── Layout/
    │   │   └── MainLayout.razor     # Navbar + observed counter
    │   ├── Pages/
    │   │   ├── Students.razor       # /students
    │   │   ├── StudentDetails.razor # /students/{id}
    │   │   ├── CreateStudent.razor  # /students/create
    │   │   └── ObservedStudents.razor # /observed
    │   ├── ApiError.razor           # Reusable error component
    │   ├── DataTable.razor          # Generic RenderFragment<T> table
    │   └── LoadingPanel.razor       # Reusable loading spinner
    ├── Models/
    │   ├── StudentDto.cs
    │   ├── CreateStudentModel.cs    # Form model with Data Annotations
    │   ├── CourseDto.cs
    │   └── StudentCourseDto.cs
    ├── Services/
    │   ├── StudentApiClient.cs      # Typed HTTP client
    │   └── ObservedStudentsState.cs # Shared state container
    └── wwwroot/js/interop.js        # JS Interop module
```

---

## Where each requirement is implemented

### Typed HTTP client
`BlazorApp/Services/StudentApiClient.cs`
Registered with `AddHttpClient<StudentApiClient>` in `Program.cs`. All HTTP calls go through this single class. No component creates `HttpClient` with `new`.

### OnInitializedAsync
- **Students.razor** – loads the full student list once on first render.
- **StudentDetails.razor** – loads the available courses list once (does not depend on the route `Id`).

### OnParametersSetAsync
- **StudentDetails.razor** – reloads the student record and their assigned courses every time the `Id` route parameter changes. Handles navigating from `/students/1` to `/students/2` without a full page reload.

### OnAfterRenderAsync
- **StudentDetails.razor** – imports `./js/interop.js` as an ES module on `firstRender == true`. The DOM must exist before `import()` is called.

### EditForm and validation
- **CreateStudent.razor** – `EditForm` with `OnValidSubmit`, `DataAnnotationsValidator`, `ValidationSummary`, and per-field `ValidationMessage`. Validation rules are defined with Data Annotations on `CreateStudentModel`.
- **StudentDetails.razor** – inline `EditForm` for assigning a course, with a manual guard that a course was selected (CourseId != 0).

Validated fields on `CreateStudentModel`:
- `IndexNumber` – required, 2–10 characters
- `FirstName` – required
- `LastName` – required
- `Email` – required, valid email format
- `Semester` – required, range 1–8

### StateContainer
`BlazorApp/Services/ObservedStudentsState.cs`
Registered as `Scoped` in `Program.cs`. Exposes `Add`, `Remove`, `Toggle`, `IsObserved`, `Count`, and an `OnChange` event. `MainLayout` and `ObservedStudents` subscribe to `OnChange` in `OnInitialized` and unsubscribe in `Dispose`.

### JS Interop
`BlazorApp/wwwroot/js/interop.js` – ES module exporting `copyToClipboard`.

Used in **StudentDetails.razor**:
- Imported with `JS.InvokeAsync<IJSObjectReference>("import", "./js/interop.js")` inside `OnAfterRenderAsync(firstRender)`.
- `copyToClipboard` is called when the user clicks 📋 next to the student's email.
- Module reference is released in `DisposeAsync()` – component implements `IAsyncDisposable`.

Also in **ObservedStudents.razor**: `JS.InvokeAsync<bool>("confirm", …)` shows a native browser confirmation dialog before removing a student.

### RenderFragment\<T\>
`BlazorApp/Components/DataTable.razor` – generic component (`@typeparam TItem`) with:
- `RenderFragment HeaderTemplate` – header cells, rendered once.
- `RenderFragment<TItem> RowTemplate` – row cells, rendered per item.

Used in **Students.razor**, **StudentDetails.razor**, and **ObservedStudents.razor**.

### ErrorBoundary
- **Students.razor** – wraps the entire data-loading section.
- **StudentDetails.razor** – wraps the courses panel separately, so a failure there does not crash the student info card above it.

---

## Answers to README questions

### 1. OnInitializedAsync vs OnParametersSetAsync
`OnInitializedAsync` runs **once** when the component is first created. Good for data that does not depend on route parameters (e.g. the full course list).
`OnParametersSetAsync` runs **every time a parameter changes**. Good for data that depends on a route value like `Id` – navigating from `/students/1` to `/students/2` reuses the component, so only `OnParametersSetAsync` fires again and the student data must be reloaded there.

### 2. Why DOM-dependent code in OnAfterRenderAsync?
Blazor writes the render tree to the real DOM only after the component method returns. Before that, DOM elements do not exist. Importing a JS module or calling functions that touch DOM nodes must therefore happen in `OnAfterRenderAsync`. The `firstRender` flag prevents repeating expensive setup on every subsequent re-render.

### 3. Why be careful with Singleton state in Blazor Server?
Blazor Server keeps each user's component tree alive on the server over a WebSocket circuit. A `Singleton` service is shared across **all users and all circuits** in the same process. If user A modifies observed students, user B sees the same list. User-specific state must be `Scoped` so each circuit gets its own instance.

### 4. What does a typed client give you compared to raw HttpClient?
- A single place to configure `BaseAddress`, default headers, serialisation options, and retry policies.
- Named, strongly-typed methods (`GetStudentAsync`, `AssignCourseAsync`) instead of scattered `GetFromJsonAsync` calls spread across components.
- Correct lifecycle: `IHttpClientFactory` handles socket pooling and DNS refresh. No `new HttpClient()` leaking sockets.
- Easier to unit test – mock `StudentApiClient`, not `HttpClient`.

### 5. NavLink vs plain `<a>`
`NavLink` renders as `<a>` but automatically adds the `active` CSS class when the current URL matches its `href`. The navigation menu highlights the current page without any manual tracking. A plain `<a>` is always passive.

### 6. What is RenderFragment\<T\> used for?
It is a delegate that takes a value of type `T` and returns a render tree fragment. It lets a parent supply the markup template while the child component supplies the data. In `DataTable<TItem>` the component iterates over items and calls `RowTemplate(item)` for each one, making the table fully generic without knowing anything about the item type.

### 7. When does JS Interop make sense?
Use it for browser-only APIs Blazor does not expose: Clipboard API, `localStorage`, `window.confirm`, scroll position, focus management, third-party JS libraries.
Avoid it for things Blazor already handles: rendering HTML, DOM event handlers (`@onclick`, `@oninput`), routing, form binding. Replacing Blazor's event system with JS creates synchronisation bugs and defeats the purpose of Blazor.

### 8. What problem does ErrorBoundary solve, and what should it not replace?
`ErrorBoundary` catches unhandled exceptions that bubble up from the render tree and shows a fallback UI instead of crashing the entire page. Without it, one bad component blanks the whole screen.
It must **not** replace `try/catch` for expected business errors (API 404, network timeout, validation failure). Those should be caught close to the source and give the user a meaningful message with a retry option – not the generic ErrorBoundary fallback.
