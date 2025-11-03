using UnityEngine;

public class WeaponEffectsSetup : MonoBehaviour
{
   
    [ContextMenu("Create All Weapon Effects")]
    public void CreateAllEffects()
    {
        Debug.Log("=== Starting Weapon Effects Setup ===");

        // 1. Crear o encontrar FirePoint
        Transform firePoint = transform.Find("FirePoint");
        if (firePoint == null)
        {
            GameObject fpGO = new GameObject("FirePoint");
            fpGO.transform.SetParent(transform);
            fpGO.transform.localPosition = new Vector3(0, 0, 0.5f);
            firePoint = fpGO.transform;
            Debug.Log("✓ FirePoint created");
        }
        else
        {
            Debug.Log("✓ FirePoint already exists");
        }

        // 2. Crear Muzzle Flash dentro de FirePoint
        Transform muzzleFlashTransform = firePoint.Find("MuzzleFlash");
        ParticleSystem muzzlePS = null;

        if (muzzleFlashTransform == null)
        {
            GameObject mfGO = new GameObject("MuzzleFlash");
            mfGO.transform.SetParent(firePoint);
            mfGO.transform.localPosition = Vector3.zero;
            mfGO.transform.localRotation = Quaternion.identity;

            muzzlePS = mfGO.AddComponent<ParticleSystem>();
            ConfigureMuzzleFlash(muzzlePS);
            Debug.Log("✓ MuzzleFlash created inside FirePoint");
        }
        else
        {
            Debug.Log("✓ MuzzleFlash already exists");
            muzzlePS = muzzleFlashTransform.GetComponent<ParticleSystem>();
            if (muzzlePS == null)
            {
                muzzlePS = muzzleFlashTransform.gameObject.AddComponent<ParticleSystem>();
                ConfigureMuzzleFlash(muzzlePS);
            }
        }

        // 3. Crear Bullet Trail (como prefab)
        GameObject trailPrefab = Resources.Load<GameObject>("BulletTrail");
        if (trailPrefab == null)
        {
            GameObject trailGO = new GameObject("BulletTrailPrefab");
            LineRenderer lr = trailGO.AddComponent<LineRenderer>();
            ConfigureBulletTrail(lr);
            Debug.Log("✓ BulletTrail prefab created (assign manually to WeaponController)");

            // No lo hacemos hijo del arma, solo existe para asignarlo
            trailGO.transform.position = Vector3.zero;
        }

        // 4. Crear Impact Effect (como prefab)
        GameObject impactPrefab = Resources.Load<GameObject>("ImpactEffect");
        if (impactPrefab == null)
        {
            GameObject impactGO = new GameObject("ImpactEffectPrefab");
            ParticleSystem impactPS = impactGO.AddComponent<ParticleSystem>();
            ConfigureImpactEffect(impactPS);
            Debug.Log("✓ ImpactEffect prefab created (assign manually to WeaponController)");

            impactGO.transform.position = Vector3.zero;
        }

        Debug.Log("==== SETUP COMPLETE! ====");
        Debug.Log("Hierarchy created:");
        Debug.Log("Weapon > FirePoint > MuzzleFlash");
        Debug.Log("\nNow in WeaponController, assign:");
        Debug.Log("1. Fire Point: Drag 'FirePoint'");
        Debug.Log("2. Muzzle Flash: Drag 'FirePoint/MuzzleFlash'");
        Debug.Log("3. Bullet Trail: Drag 'BulletTrailPrefab' (LineRenderer)");
        Debug.Log("4. Impact Effect: Drag 'ImpactEffectPrefab' (GameObject)");
    }

    void ConfigureMuzzleFlash(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = 0.1f;
        main.startLifetime = 0.1f;
        main.startSpeed = 0f;
        main.startSize = 0.5f;
        main.startColor = new Color(1f, 0.9f, 0.3f); // Amarillo brillante
        main.maxParticles = 10;
        main.loop = false;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0, 5)
        });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 25f;
        shape.radius = 0.1f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        // Crear material simple
        Material mat = new Material(Shader.Find("Particles/Standard Unlit"));
        mat.SetColor("_Color", new Color(1f, 0.9f, 0.3f));
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(1f, 0.9f, 0.3f) * 2f);
        renderer.material = mat;

        Debug.Log("  - MuzzleFlash configured: Yellow flash, 5 particles, 0.1s duration");
    }

    void ConfigureBulletTrail(LineRenderer lr)
    {
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.positionCount = 2;

        Material mat = new Material(Shader.Find("Sprites/Default"));
        lr.material = mat;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.yellow, 0f),
                new GradientColorKey(Color.yellow, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        lr.colorGradient = gradient;

        lr.numCapVertices = 2;
        lr.alignment = LineAlignment.View;

        Debug.Log("  - BulletTrail configured: Yellow line with fade");
    }

    void ConfigureImpactEffect(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = 0.3f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.15f);
        main.startColor = new Color(1f, 0.6f, 0.2f); // Naranja
        main.maxParticles = 20;
        main.loop = false;
        main.playOnAwake = true;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0, 15)
        });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.3f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        Material mat = new Material(Shader.Find("Particles/Standard Unlit"));
        mat.SetColor("_Color", new Color(1f, 0.6f, 0.2f));
        renderer.material = mat;

        Debug.Log("  - ImpactEffect configured: Orange sparks, hemisphere shape");
    }
}