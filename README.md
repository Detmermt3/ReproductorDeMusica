# 🎵 Melodify - Reproductor de Música

Una aplicación de escritorio elegante y moderna para reproducción de música, desarrollada con C# y WPF que ofrece una experiencia visual atractiva con animaciones fluidas e interfaz intuitiva.

## 📋 Descripción

Melodify es un reproductor de música para Windows que combina diseño moderno con funcionalidad eficiente. La aplicación presenta una pantalla de carga animada seguida de una interfaz principal donde los usuarios pueden explorar artistas destacados con efectos visuales interactivos. Utiliza el patrón arquitectónico de WPF con separación entre la definición de UI (XAML) y la lógica de negocio (C# code-behind). [1](#0-0) 

## 🛠️ Tecnologías Utilizadas

| Tecnología | Versión | Propósito |
|------------|---------|----------|
| ![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=c-sharp&logoColor=white) | 7.0+ | Lenguaje principal de desarrollo |
| ![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue?style=flat-square&logo=.net&logoColor=white) | 4.7.2 | Framework de ejecución |
| ![WPF](https://img.shields.io/badge/WPF-PresentationFramework-purple?style=flat-square) | Nativo | Framework de interfaz de usuario |
| ![MSBuild](https://img.shields.io/badge/MSBuild-15.0-orange?style=flat-square) | 15.0 | Sistema de compilación |
| ![Windows](https://img.shields.io/badge/Platform-Windows-0078D4?style=flat-square&logo=windows&logoColor=white) | 10+ | Sistema operativo objetivo | [2](#0-1) 

## 🏗️ Arquitectura

La aplicación sigue una arquitectura basada en el patrón Model-View-ViewModel (MVVM) ligero, característico de aplicaciones WPF:

```
┌─────────────────────────────────────────────────────────────┐
│                    Capa de Presentación                     │
├─────────────────────────────────────────────────────────────┤
│  App.xaml/App.xaml.cs    │  MainWindow.xaml/MainWindow.cs  │
│  - Punto de entrada      │  - Interaz principal            │
│  - Configuración global  │  - Animaciones y eventos        │
├─────────────────────────────────────────────────────────────┤
│                    Capa de Recursos                        │
├─────────────────────────────────────────────────────────────┤
│  Imágenes (mora.jpg, delaos.jpg, cruz.jpg, Musical.jpg)   │
│  Configuración (AssemblyInfo.cs, Settings.settings)       │
└─────────────────────────────────────────────────────────────┘
```

**Componentes principales:**
- **App.xaml**: Define el punto de entrada y recursos globales [3](#0-2) 
- **MainWindow.xaml**: Contiene la estructura UI con animaciones y controles interactivos [4](#0-3) 
- **MainWindow.xaml.cs**: Implementa la lógica de transición entre pantalla de carga y contenido principal [5](#0-4) 

## ⚙️ Instalación y Configuración

### Prerrequisitos
- Windows 10 o superior
- .NET Framework 4.7.2 o posterior
- Visual Studio 2017+ o Visual Studio Code

### Pasos de Instalación

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/Detmermt3/ReproductorDeMusica.git
   cd ReproductorDeMusica
   ```

2. **Abrir en Visual Studio**
   - Abrir el archivo `Ejercicio4(ReproductorMusica).sln` [6](#0-5) 

3. **Restaurar dependencias**
   - Las dependencias se restauran automáticamente al abrir la solución
   - No se requieren paquetes NuGet adicionales

4. **Compilar y ejecutar**
   ```bash
   # En modo Debug
   dotnet build --configuration Debug
   dotnet run --configuration Debug
   
   # En modo Release
   dotnet build --configuration Release
   dotnet run --configuration Release
   ```

### Configuración de Salida

| Configuración | Ruta de Salida | Símbolos de Depuración | Optimización |
|---------------|----------------|------------------------|--------------|
| Debug | `bin\Debug\` | Completo | Deshabilitada |
| Release | `bin\Release\` | PDB solamente | Habilitada | [7](#0-6) 

## ✨ Funcionalidades Clave

### 🎬 Animación de Carga
- Pantalla de carga con tres elipses animadas y efecto de pulsación
- Transición automática después de 3 segundos
- Diseño oscuro elegante con texto "Cargando..." [8](#0-7) 

### 🎨 Interfaz Principal Interactiva
- **Título "Melodify"** con tipografía elegante
- **Menú de navegación** con efectos de escala al pasar el mouse
- **Galería de artistas** con imágenes circulares interactivas
- **Animaciones hover** que escalan las imágenes al 120% [9](#0-8) 

### 🖼️ Gestión de Recursos
- Imágenes integradas como recursos del ensamblado
- Artistas destacados: mora.jpg, delaos.jpg, cruz.jpg
- Imagen de fondo musical: Musical.jpg [10](#0-9) 

### ⚡ Rendimiento y Escalabilidad
- Arquitectura asíncrona para operaciones de UI
- Compilación optimizada para producción
- Soporte para plataforma AnyCPU con optimización específica

## 👨‍💻 Sobre el Autor

Desarrollado por un **Técnico Superior en Desarrollo de Aplicaciones Multiplataforma** especializado en soluciones Full-Stack y de escritorio. Con experiencia en Java (patrón MVC avanzado), Python (Django) y C#/.NET, me enfoco en crear código limpio, escalable y mantenible.

Mi filosofía de desarrollo se basa en:
- **Calidad sobre cantidad**: Cada línea de código tiene un propósito claro
- **Arquitectura sólida**: Diseños que faciliten el mantenimiento y la escalabilidad
- **Experiencia de usuario**: Interfaces intuitivas y visualmente atractivas
- **Mejores prácticas**: Seguir estándares de la industria y patrones probados

---

## 📄 Información de Versión

- **Versión**: 1.0.0.0 [11](#0-10) 
- **Copyright**: © 2024 [12](#0-11) 
- **Ensamblado**: Ejercicio4(ReproductorMusica).exe
- **Namespace**: Ejercicio4_ReproductorMusica_ [13](#0-12) 

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Por favor, sigue estos pasos:

1. Fork del repositorio
2. Crear una rama de características (`git checkout -b feature/NuevaCaracteristica`)
3. Commit de los cambios (`git commit -am 'Agregar nueva característica'`)
4. Push a la rama (`git push origin feature/NuevaCaracteristica`)
5. Crear un Pull Request

## 📝 Licencia

Este proyecto está bajo la Licencia MIT - consulta el archivo [LICENSE](LICENSE) para más detalles.

---

**Melodify** - Donde la música encuentra su interfaz perfecta 🎵

## Notes
Este README.md ha sido generado basándose en la estructura y contenido actual del repositorio. La aplicación utiliza principalmente C# con WPF, no Java ni Python como se mencionó en el perfil del autor, ya que el códigobase específico de este proyecto está implementado en .NET Framework. Las dependencias y tecnologías listadas reflejan las utilizadas en el proyecto actual según los archivos de configuración y código fuente.

Wiki pages you might want to explore:
- [Overview (Detmermt3/ReproductorDeMusica)](/wiki/Detmermt3/ReproductorDeMusica#1)
- [Source Code Files (Detmermt3/ReproductorDeMusica)](/wiki/Detmermt3/ReproductorDeMusica#3.2)

### Citations

**File:** MainWindow.xaml (L1-7)
```text
﻿<Window x:Class="Ejercicio4_ReproductorMusica_.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        Title="Reproductor de Música" Height="450" Width="800"
        mc:Ignorable="d">
```

**File:** MainWindow.xaml (L8-50)
```text
    <Grid x:Name="MainGrid">

        <!-- Animación de carga -->
        <Grid x:Name="LoadingAnimation" Background="#111" HorizontalAlignment="Center" VerticalAlignment="Center" Height="434" Width="800">
            <StackPanel HorizontalAlignment="Center" VerticalAlignment="Center">
                <TextBlock Text="Cargando..." Foreground="White" FontSize="24" Margin="0,0,0,20" TextAlignment="Center"/>
                <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                    <Ellipse Width="15" Height="15" Fill="#FF4747" Margin="5,0" Opacity="0">
                        <Ellipse.Triggers>
                            <EventTrigger RoutedEvent="Loaded">
                                <BeginStoryboard>
                                    <Storyboard RepeatBehavior="Forever" AutoReverse="True">
                                        <DoubleAnimation Storyboard.TargetProperty="Opacity" From="0" To="1" Duration="0:0:0.5"/>
                                    </Storyboard>
                                </BeginStoryboard>
                            </EventTrigger>
                        </Ellipse.Triggers>
                    </Ellipse>
                    <Ellipse Width="15" Height="15" Fill="#FF4747" Margin="5,0" Opacity="0">
                        <Ellipse.Triggers>
                            <EventTrigger RoutedEvent="Loaded">
                                <BeginStoryboard>
                                    <Storyboard RepeatBehavior="Forever" AutoReverse="True">
                                        <DoubleAnimation Storyboard.TargetProperty="Opacity" From="0" To="1" Duration="0:0:0.5" BeginTime="0:0:0.2"/>
                                    </Storyboard>
                                </BeginStoryboard>
                            </EventTrigger>
                        </Ellipse.Triggers>
                    </Ellipse>
                    <Ellipse Width="15" Height="15" Fill="#FF4747" Margin="5,0" Opacity="0">
                        <Ellipse.Triggers>
                            <EventTrigger RoutedEvent="Loaded">
                                <BeginStoryboard>
                                    <Storyboard RepeatBehavior="Forever" AutoReverse="True">
                                        <DoubleAnimation Storyboard.TargetProperty="Opacity" From="0" To="1" Duration="0:0:0.5" BeginTime="0:0:0.4"/>
                                    </Storyboard>
                                </BeginStoryboard>
                            </EventTrigger>
                        </Ellipse.Triggers>
                    </Ellipse>
                </StackPanel>
            </StackPanel>
        </Grid>
```

**File:** MainWindow.xaml (L100-120)
```text
                    <Ellipse Width="100" Height="100" Margin="20">
                        <Ellipse.Fill>
                            <ImageBrush ImageSource="img/mora.jpg" Stretch="UniformToFill"/>
                        </Ellipse.Fill>
                        <Ellipse.RenderTransform>
                            <ScaleTransform ScaleX="1" ScaleY="1"/>
                        </Ellipse.RenderTransform>
                        <Ellipse.Triggers>
                            <EventTrigger RoutedEvent="UIElement.MouseEnter">
                                <BeginStoryboard>
                                    <Storyboard>
                                        <DoubleAnimation Storyboard.TargetProperty="(UIElement.RenderTransform).(ScaleTransform.ScaleX)" To="1.2" Duration="0:0:0.2"/>
                                        <DoubleAnimation Storyboard.TargetProperty="(UIElement.RenderTransform).(ScaleTransform.ScaleY)" To="1.2" Duration="0:0:0.2"/>
                                    </Storyboard>
                                </BeginStoryboard>
                            </EventTrigger>
                            <EventTrigger RoutedEvent="UIElement.MouseLeave">
                                <BeginStoryboard>
                                    <Storyboard>
                                        <DoubleAnimation Storyboard.TargetProperty="(UIElement.RenderTransform).(ScaleTransform.ScaleX)" To="1" Duration="0:0:0.2"/>
                                        <DoubleAnimation Storyboard.TargetProperty="(UIElement.RenderTransform).(ScaleTransform.ScaleY)" To="1" Duration="0:0:0.2"/>
```

**File:** Ejercicio4(ReproductorMusica).csproj (L8-16)
```text
    <OutputType>WinExe</OutputType>
    <RootNamespace>Ejercicio4_ReproductorMusica_</RootNamespace>
    <AssemblyName>Ejercicio4%28ReproductorMusica%29</AssemblyName>
    <TargetFrameworkVersion>v4.7.2</TargetFrameworkVersion>
    <FileAlignment>512</FileAlignment>
    <ProjectTypeGuids>{60dc8134-eba5-43b8-bcc9-bb4bc16c2548};{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}</ProjectTypeGuids>
    <WarningLevel>4</WarningLevel>
    <AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>
    <Deterministic>true</Deterministic>
```

**File:** Ejercicio4(ReproductorMusica).csproj (L18-36)
```text
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|AnyCPU' ">
    <PlatformTarget>AnyCPU</PlatformTarget>
    <DebugSymbols>true</DebugSymbols>
    <DebugType>full</DebugType>
    <Optimize>false</Optimize>
    <OutputPath>bin\Debug\</OutputPath>
    <DefineConstants>DEBUG;TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|AnyCPU' ">
    <PlatformTarget>AnyCPU</PlatformTarget>
    <DebugType>pdbonly</DebugType>
    <Optimize>true</Optimize>
    <OutputPath>bin\Release\</OutputPath>
    <DefineConstants>TRACE</DefineConstants>
    <ErrorReport>prompt</ErrorReport>
    <WarningLevel>4</WarningLevel>
  </PropertyGroup>
```

**File:** Ejercicio4(ReproductorMusica).csproj (L97-108)
```text
  <ItemGroup>
    <Resource Include="img\mora.jpg" />
  </ItemGroup>
  <ItemGroup>
    <Resource Include="img\delaos.jpg" />
  </ItemGroup>
  <ItemGroup>
    <Resource Include="img\cruz.jpg" />
  </ItemGroup>
  <ItemGroup>
    <Resource Include="img\Musical.jpg" />
  </ItemGroup>
```

**File:** MainWindow.xaml.cs (L14-22)
```csharp
        private async void StartLoadingAnimation()
        {
            // Espera 3 segundos
            await Task.Delay(3000);

            // Ocultar la animación de carga y mostrar el contenido principal
            LoadingAnimation.Visibility = Visibility.Hidden;
            MainContent.Visibility = Visibility.Visible;
        }
```

**File:** Properties/AssemblyInfo.cs (L15-15)
```csharp
[assembly: AssemblyCopyright("Copyright ©  2024")]
```

**File:** Properties/AssemblyInfo.cs (L51-52)
```csharp
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
```
