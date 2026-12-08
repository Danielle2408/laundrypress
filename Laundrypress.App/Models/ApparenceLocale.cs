namespace Laundrypress.App.Services;

public enum ThemeMode { Clair, Sombre, Systeme }
public enum AccentCouleur { Orange, Bleu, Vert, Violet }
public enum TaillePolice { Normale, Grande }
public enum ReglageAnimations { Completes, Reduites }

public sealed record ApparenceLocale(
    ThemeMode Theme = ThemeMode.Clair,
    AccentCouleur Accent = AccentCouleur.Orange,
    TaillePolice TaillePolice = TaillePolice.Normale,
    ReglageAnimations Animations = ReglageAnimations.Completes);