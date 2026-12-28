using UnityEngine;

namespace myscripts.ui.ChooseFunction
{
    public class SoundwsSelectionEffect : SelectionEffect
    {
        [SerializeField] private AudioClip music;
        private SoundwsController soundwsController;
        
        protected override void Awake()
        {
            soundwsController = GameObject.Find("SoundsController").GetComponent<SoundwsController>();
        }

        public override void OnSelected()
        {
            if (soundwsController != null)
                soundwsController.PlayMusic(music);
        }

        public override void OnDeselected()
        {
        }
    }
}