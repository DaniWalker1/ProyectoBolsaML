# Guía de Contribución

¡Gracias por tu interés en contribuir a **ProyectoBolsaML**!

## Cómo contribuir

1. Revisa los *issues* abiertos o abre uno nuevo antes de iniciar cambios grandes.
2. Haz un *fork* del repositorio y crea una rama descriptiva (`feat/...`, `fix/...`, `docs/...`).
3. Verifica que la solución compile sin errores:

```powershell
dotnet restore ProyectoBolsaML.sln
dotnet build ProyectoBolsaML.sln --no-restore --configuration Release
```

4. Abre un Pull Request explicando claramente el cambio y el comportamiento esperado.
5. Sigue el [Código de Conducta](CODE_OF_CONDUCT.md).
