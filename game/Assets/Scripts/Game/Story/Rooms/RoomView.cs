using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Game
{
    /// <summary>
    /// Shows a plate as a 3D room, or with its lights alive and the weather moving outside its window, over the plate itself, whenever <see cref="LiveRooms"/> is on and
    /// the plate that's up has one. It goes by the picture the plate's image is showing, so the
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
        Sprite _shown;
        Vector2 _pictureSize;
        bool _still;

        /// <summary>The plate showing as a room now, or null while it's painted.</summary>
        public string Room => _image.enabled ? _room.Tag : null;

        public Graphic Graphic => _image;

        /// <summary>Lays a room over a plate's image, the size of it and moving with it.</summary>
        public static RoomView Over(Image plate)
        {
            var go = new GameObject("Room", typeof(RectTransform), typeof(RawImage), typeof(RoomView));
            go.transform.SetParent(plate.transform, false);
            UiKit.Stretch((RectTransform)go.transform);
            var view = go.GetComponent<RoomView>();
            view._plate = plate;
            view._image = go.GetComponent<RawImage>();
            view._image.raycastTarget = false;
            view._image.enabled = false;
            return view;
        }

        /// <summary>Draws the room for this frame. <paramref name="talk"/> is how far into a conversation it is, 0 to 1.</summary>
        public void Step(float talk)
        {
            if (!_plate.isActiveAndEnabled) return;
            var sprite = LiveRooms.On ? _plate.sprite : null;
            if (sprite != _shown) Change(sprite);
            if (_room == null) return;
            var rect = _plate.rectTransform;
            float column = rect.rect.width > 0 ? 0.5f - rect.anchoredPosition.x / rect.rect.width : 0.5f;
            float seconds = Time.unscaledTime;
            var stand = _motion.At(seconds, column, talk, _still || _room.IsFlat ? 0 : LiveRooms.Movement);
            _picture.Draw(_room, sprite.texture, stand, i => _still ? 0 : _motion.LightAt(seconds, i, (LightKind)_room.Lights[i].w),
                _room.Window != null ? _motion.FallAt(_still ? 0 : seconds, _room.Window.Falling, _room.Window.Dark) : default);
        }

        void Change(Sprite sprite)
        {
            _shown = sprite;
            _room?.Dispose();
            _room = sprite != null ? RoomSkin.For(sprite) : null;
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
