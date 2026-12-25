using System;
using System.Collections.Generic;
using System.Linq;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Game
{
    /// <summary>
    /// Draws over a plate in layers what it's really made of, with its lights alive and the weather
    /// moving (<see cref="RoomSkin"/>). It goes by the picture the plate's image is showing, so the
    /// story and the place screens put plates up as they always have, and the image goes on
    /// deciding where the plate sits and how it's panned.
    /// </summary>
    public sealed class RoomView : MonoBehaviour
    {
        readonly RoomMotion _motion = new RoomMotion();

        Image _plate;
        RawImage _image;
        RoomPicture _picture;
        RoomSkin _room;
        RoomVisit _visit;
        int _crowdOf;
        Sprite _shown;
        Vector2 _pictureSize;
        bool _still, _alone;

        /// <summary>The plate showing in layers now, or null while it's painted.</summary>
        public string Room => _image.enabled ? _room.Tag : null;

        public Graphic Graphic => _image;

        /// <summary>The groups in at Kasia's, back to front, or none; for tests.</summary>
        public IReadOnlyList<string> WhosIn => _room?.Crowd == null ? Array.Empty<string>() : _room.Crowd.Groups.Select(g => g.Name).ToArray();

        /// <summary>Lays a room over a plate's image, the size of it and moving with it. Who's in is the <paramref name="visit"/>'s. <paramref name="alone"/> is for a plate with no <see cref="SceneStage"/> to step it.</summary>
        public static RoomView Over(Image plate, RoomVisit visit = null, bool alone = false)
        {
            var go = new GameObject("Room", typeof(RectTransform), typeof(RawImage), typeof(RoomView));
            go.transform.SetParent(plate.transform, false);
            UiKit.Stretch((RectTransform)go.transform);
            var view = go.GetComponent<RoomView>();
            view._plate = plate;
            view._visit = visit;
            view._alone = alone;
            view._image = go.GetComponent<RawImage>();
            view._image.raycastTarget = false;
            view._image.enabled = false;
            return view;
        }

        /// <summary>Draws the room for this frame.</summary>
        public void Step()
        {
            var sprite = _plate.isActiveAndEnabled ? _plate.sprite : null;
            if (sprite != null && !RoomSkin.Has(sprite.name)) sprite = null;
            if (sprite != _shown || sprite != null && _visit != null && _visit.Seed != _crowdOf) Change(sprite);
            if (_room == null) return;
            // The last plate fades out over the new one.
            _image.color = _plate.color;
            float seconds = Time.unscaledTime;
            _picture.Draw(_room, sprite.texture, i => _still ? 0 : _motion.LightAt(seconds, i, (LightKind)_room.Lights[i].w),
                _room.Window != null ? _motion.FallAt(_still ? 0 : seconds, _room.Window.Falling, _room.Window.Dark) : default,
                i => _still ? Shot.Painted : _motion.ShotAt(seconds, i));
        }

        void LateUpdate()
        {
            if (_alone) Step();
        }

        void Change(Sprite sprite)
        {
            _shown = sprite;
            _crowdOf = _visit?.Seed ?? 0;
            _room?.Dispose();
            _room = sprite != null ? RoomSkin.For(sprite, _visit) : null;
            _still = ReducedMotion.Asked();
            // Another place's plates may be another size.
            if (_picture != null && _room != null && _room.Size != _pictureSize) DropPicture();
            if (_room != null)
            {
                _pictureSize = _room.Size;
                _picture ??= new RoomPicture(_room.Size);
                _image.texture = _picture.Texture;
            }
            else
            {
                DropPicture();
            }
            _image.enabled = _room != null && _image.texture != null;
        }

        /// <summary>The screen's away: let its picture go until it's back.</summary>
        void OnDisable()
        {
            if (_plate != null) Change(null);
        }

        void DropPicture()
        {
            _picture?.Dispose();
            _picture = null;
            _image.texture = null;
        }
    }
}
