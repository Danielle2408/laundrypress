namespace Laundrypress.App.Models;

/// <summary>Résultat atomique des opérations qui protègent le dernier administrateur actif.</summary>
public enum ResultatChangementAdmin
{
    Ok,
    DernierAdmin,
    NonTrouve
}
