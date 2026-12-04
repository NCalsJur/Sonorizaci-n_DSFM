using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Audio/Superficies de pasos")]
public sealed class FootstepSurfaceMap : ScriptableObject
{
    [SerializeField] private string defaultSoundId = "step_dirt";
    [SerializeField] private Surface[] surfaces;

    public string GetSoundId(RaycastHit2D hit)
    {
        Sprite sprite = GetGroundSprite(hit);
        if (surfaces == null)
            return defaultSoundId;

        // Un sprite concreto permite distinguir hierba y roca aunque compartan atlas.
        foreach (var surface in surfaces)
        {
            if (sprite != null && surface.sprites != null && Array.IndexOf(surface.sprites, sprite) >= 0)
                return surface.soundId;
        }

        foreach (var surface in surfaces)
        {
            bool matchesMaterial = surface.material != null && surface.material == hit.collider.sharedMaterial;
            bool matchesTexture = sprite != null && surface.texture != null && sprite.texture == surface.texture;
            if (matchesMaterial || matchesTexture)
                return surface.soundId;
        }
        return defaultSoundId;
    }

    private static Sprite GetGroundSprite(RaycastHit2D hit)
    {
        if (hit.collider.TryGetComponent<Tilemap>(out var tilemap))
        {
            Vector2 pointInsideGround = hit.point - hit.normal * 0.01f;
            Vector3 point = new Vector3(pointInsideGround.x, pointInsideGround.y, tilemap.transform.position.z);
            return tilemap.GetSprite(tilemap.WorldToCell(point));
        }
        var renderer = hit.collider.GetComponentInParent<SpriteRenderer>();
        if (renderer == null)
            renderer = hit.collider.GetComponentInChildren<SpriteRenderer>();
        return renderer != null ? renderer.sprite : null;
    }

    [Serializable]
    private struct Surface
    {
        public string soundId;
        public Sprite[] sprites;
        public Texture2D texture;
        public PhysicsMaterial2D material;
    }
}
