using UnityEngine;

public static class Toque
{
    // True se o collider pertence a uma das mãos (Interactor do VRTK)
    public static bool EMao(Collider c)
    {
        for (Transform t = c.transform; t != null; t = t.parent)
            if (t.name.Contains("Interactor")) return true;
        return false;
    }
}
