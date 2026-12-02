# Lista de cotejo — Proyecto Final

**Instituto Tecnológico Superior de Teziutlán — Maestría en Sistemas Computacionales**
**Materia:** Tecnologías de Programación

## Indicaciones

Aplicación .NET MAUI de tema libre que integra los temas vistos en el curso. Se indica en qué archivo está cada elemento y se marca la casilla de **Cumple** solo si puede demostrarse en ejecución. Los temas más complejos valen más; el cumplimiento parcial recibe puntaje proporcional. El proyecto está alojado en GitHub.

## Rúbrica

| #   | Tema | Qué debe evidenciar el proyecto | Cumple | Valor | Archivo(s) |
| --- | ---- | ------------------------------- | :----: | :---: | ---------- |
| 1   | Clase abstracta y encapsulamiento | Al menos dos clases abstractas; propiedades con validación y campos privados. | ☐ | 5 | `Models/Activo.cs`<br>`Models/Usuario.cs`<br>`Models/ActivoOficina.cs` |
| 2   | Herencia | Jerarquía con mínimo 3 clases derivadas, cada una con un dato o comportamiento propio. | ☐ | 6 | `Models/Electronico.cs`<br>`Models/EquipoRed.cs`<br>`Models/ActivoOficina.cs`<br>`Models/JefeInformatica.cs` |
| 3   | Interfaces | Mínimo 2 interfaces implementadas por las clases del proyecto. | ☐ | 6 | `Models/Interfaces/IAutorizadorSolicitudes.cs`<br>`Models/Interfaces/IGestorActivos.cs`<br>`Models/JefeInformatica.cs`<br>`Models/TecnicoInformatica.cs` |
| 4   | Polimorfismo | Métodos virtuales/override o abstractos, invocados desde una colección del tipo base. | ☐ | 8 | `Models/Activo.cs`<br>`Models/Electronico.cs`<br>`Models/EquipoRed.cs`<br>`ViewModels/ActivoDetalleViewModel.cs` |
| 5   | Genéricos | Una clase genérica con restricción `where` y un método genérico usado con 2 o más tipos. | ☐ | 11 | `Services/ColeccionSegura.cs`<br>`ViewModels/ActivosViewModel.cs`<br>`ViewModels/SolicitudesViewModel.cs` |
| 6   | MAUI: interfaz y MVVM | Mínimo 3 páginas XAML, data binding, `ObservableCollection` y ViewModels. | ☐ | 10 | `ViewModels/BaseViewModel.cs`<br>`ViewModels/ActivosViewModel.cs`<br>`Views/Auth/LoginPage.xaml`<br>`Views/Tabs/DashboardPage.xaml`<br>`Views/Tabs/ActivosPage.xaml` |
| 7   | MAUI: navegación y listas | Navegación con Shell (con parámetros) y `CollectionView` con `DataTemplate` para mostrar los datos. | ☐ | 5 | `AppShell.xaml`<br>`AppShell.xaml.cs`<br>`ViewModels/ActivosViewModel.cs`<br>`Views/Tabs/ActivosPage.xaml` |
| 8   | Hilos: async/await | Operación larga con `Task.Run` o `async`/`await` sin congelar la interfaz. | ☐ | 7 | `Services/ActivoService.cs`<br>`Services/SolicitudService.cs`<br>`ViewModels/ActivosViewModel.cs` |
| 9   | Hilos: progreso y cancelación | `IProgress<T>` en una barra de progreso u otro componente y `CancellationToken` con botón Cancelar. | ☐ | 9 | `Services/ActivoService.cs`<br>`ViewModels/ActivosViewModel.cs`<br>`Views/Tabs/ActivosPage.xaml` |
| 10  | Hilos: sincronización | `lock` o `Interlocked` sobre un recurso compartido y uso de `MainThread` para actualizar la UI. | ☐ | 9 | `Services/ColeccionSegura.cs`<br>`ViewModels/BaseViewModel.cs` |
| 11  | Base de datos SQL Server | Mínimo 3 tablas relacionadas (llaves primarias y foráneas), con script de creación. La app se conecta directamente o mediante una API. | ☐ | 10 | `Documentation/InventariosDB.sql`<br>`Services/SqlConnectionFactory.cs`<br>`Services/SqlUsuarioRepository.cs`<br>`Services/ActivoService.cs` |
| 12  | CRUD y consultas JOIN | Las 4 operaciones (crear, leer, actualizar, eliminar) desde la app y al menos 2 consultas con JOIN mostradas en pantalla. | ☐ | 14 | `Services/ActivoService.cs`<br>`Services/SolicitudService.cs`<br>`Services/MovimientoService.cs`<br>`Views/Activos/ActivoFormPage.xaml`<br>`Views/Tabs/MovimientosPage.xaml` |
|     | **Total** | | | **100** | |

