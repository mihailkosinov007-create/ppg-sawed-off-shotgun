using UnityEngine;

namespace MauserMod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Mauser C96",
                    DescriptionOverride = "German pistol from the WWII",
                    NameToOrderByOverride = "Pistol",
                    CategoryOverride = ModAPI.FindCategory("Firearms"),
                    ThumbnailOverride = ModAPI.LoadSprite("img/mauser1.png"),

                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("img/mauser.png", 1f);
                        Instance.FixColliders();

                        Instance.transform.localScale = new Vector3(0.15f, 0.15f, 1f);

                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        phys.TrueInitialMass = 0.7f;
                        phys.InitialMass = 0.7f;
                        phys.rigidbody.mass = 0.7f;
                        phys.HoldingPositions = new[]
                        {
                            new Vector3(1.2f, -0.55f)
                        };


                        float inv = 1f / Instance.transform.localScale.x;
                        bool found = false;

                        foreach (var comp in Instance.GetComponents<MonoBehaviour>())
                        {
                            if (comp == null) continue;
                            var t = comp.GetType();

                            foreach (var f in t.GetFields(System.Reflection.BindingFlags.Public
                                | System.Reflection.BindingFlags.NonPublic
                                | System.Reflection.BindingFlags.Instance))
                            {
                                var n = f.Name.ToLower();
                                if (!(n.Contains("muzzle") || n.Contains("firepoint")
                                      || n.Contains("shootpos") || n.Contains("barrel")
                                      || n.Contains("spawnpos")))
                                    continue;

                                if (f.FieldType == typeof(Transform))
                                {
                                    var tr = (Transform)f.GetValue(comp);
                                    if (tr != null)
                                    {
                                        tr.localPosition += new Vector3(0.5f * inv, 0f, 0f);
                                        found = true;
                                    }
                                }
                                else if (f.FieldType == typeof(Vector2))
                                {
                                    var v = (Vector2)f.GetValue(comp);
                                    f.SetValue(comp, v + new Vector2(0.5f * inv, 0f));
                                    found = true;
                                }
                                else if (f.FieldType == typeof(Vector3))
                                {
                                    var v = (Vector3)f.GetValue(comp);
                                    f.SetValue(comp, v + new Vector3(0.5f * inv, 0f, 0f));
                                    found = true;
                                }
                            }
                        }

                    }
                }
            );
        }
    }
}
