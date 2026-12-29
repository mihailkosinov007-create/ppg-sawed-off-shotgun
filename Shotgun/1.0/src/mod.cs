using UnityEngine;

namespace ShotgunMod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Shotgun"),
                    NameOverride = "Sawed-off Shotgun",
                    DescriptionOverride = "Powerful shotgun.",
                    NameToOrderByOverride = "Shotgun",
                    CategoryOverride = ModAPI.FindCategory("Firearms"),
                    ThumbnailOverride = ModAPI.LoadSprite("img/shotgun1.png"),

                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("img/shotgun.png", 1f);

                        Instance.FixColliders();

                        Instance.transform.localScale = new Vector3(0.4f, 0.4f, 1f);

                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        phys.TrueInitialMass = 0.7f;
                        phys.InitialMass = 0.7f;
                        phys.rigidbody.mass = 0.7f;
                        phys.HoldingPositions = new[]
                        {
                            new Vector3(-0.50f, -0.05f)   
                        };
                    }
                });
        }
    }
}
