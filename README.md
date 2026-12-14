# Particle Life 2D (MonoGame)

This is an interactive Particle Life simulator built on the MonoGame framework.
You can define rules for the interactions between different types of particles and
observe the complex, orderly, and almost lifelike patterns that emerge from these
interactions.

The particle simulation of this project is currently performed on the CPU entirely, without GPU-accelerated computation.
As a result, performance may become CPU-bound, particularly with a large number of particles being densely clustered.
Actual performance depends on hardware specifications and simulation settings.

## Screenshot

![Particle Life 2D Screenshot](docs/images/screenshot_1.jpg)

## Features

- Real-time particle simulation
- Customizable interaction rules
- Interactive mouse tools
- Saving & loading simulation snapshots

## Project Structure

This project consists of the following four sub-projects:

- `ParticleLife2D.Content`

    A MonoGame Content Builder project migrated from the legacy MGCB workflow.
    It was created using the `mgcb` template by following the guide
    [**Content Builder, Part 4: Migrating from MGCB**](https://docs.monogame.net/articles/getting_started/content_pipeline/content_builder/migrating_from_mgcb.html).

- `ParticleLife2D.Core`

    Contains the core application logic, simulation system, and shared components.

- `ParticleLife2D.DesktopGL`

    The DesktopGL platform implementation, which uses OpenGL as its graphics backend.
    MonoGame DesktopGL platform supports **Windows (8.1+)**, **macOS (Catalina 10.15+)** and **Linux (64bit-only)**.
    Learn more from [MonoGame Supported Platforms](https://docs.monogame.net/articles/getting_started/platforms.html#desktopgl).

- `ParticleLife2D.WindowsDX`

    The WindowsDX platform implementation, which uses DirectX as its graphics backend.
    MonoGame WindowsDX platform supports **Windows (8.1+)** only.
    Learn more from [MonoGame Supported Platforms](https://docs.monogame.net/articles/getting_started/platforms.html#windowsdx).

## Build & Run

You can follow the steps to build and run this application from source.

1. **Prerequisites**

    - .NET SDK 10.0
    - Git

2. **Get source code**
    
    You can get the source code for a particular version from [Releases](https://github.com/dony-hsieh/particle-life-2d-monogame/releases)
    page, or just clone this repository.

    ```bash
    git clone https://github.com/dony-hsieh/particle-life-2d-monogame.git
    cd particle-life-2d-monogame
    ```

3. **Build**

    - **Build the solution**

        ```bash
        dotnet build ParticleLife2D.slnx -c Release
        ```

    - **Build for specific platform**
                                                                                    
        If you want to build a specific platform project, you have to build the `ParticleLife2D.Content` first:

        ```bash
        dotnet build ParticleLife2D.Content/ParticleLife2D.Content.csproj -c Release
        ```

        Then you can do:

        ```bash
        dotnet build ParticleLife2D.DesktopGL/ParticleLife2D.DesktopGL.csproj -c Release
        ```
        ```bash
        dotnet build ParticleLife2D.WindowsDX/ParticleLife2D.WindowsDX.csproj -c Release
        ```

4. **Run**

    Run the desired platform project:

    ```bash
    dotnet run --project ParticleLife2D.DesktopGL/ParticleLife2D.DesktopGL.csproj -c Release
    ```
    ```bash
    dotnet run --project ParticleLife2D.WindowsDX/ParticleLife2D.WindowsDX.csproj -c Release
    ```

## License

Copyright (C) 2026 Dony Hsieh

**Particle Life 2D (MonoGame)** is licensed under the GNU General Public License v3.0.
See the [LICENSE](LICENSE.txt) file for more details.

This project uses third-party components, including code and fonts.
For further information, please refer to the [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES.md) file.
