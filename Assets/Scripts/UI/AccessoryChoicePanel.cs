using DungeonThreeBlades.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace DungeonThreeBlades.UI
{
    public class AccessoryChoicePanel : MonoBehaviour
    {
        [SerializeField] private Card[] cards=new Card[3];
        private Action<AccessoryData> _onChosen;
        public void Show(List<AccessoryData> options,Action<AccessoryData> onChosen)
        {
            _onChosen = onChosen;
            gameObject.SetActive(true);
            for(int i = 0; i < cards.Length; i++)
            {
                var card = cards[i];
                if(card==null||card.button==null)continue;
                bool has=i<options.Count;
                card.button.gameObject.SetActive(has);
                if(!has) continue;
                var data=options[i];
                if (card.icon != null) card.icon.sprite = data.Icon;
                if (card.nameText != null) card.nameText.text = data.DisplayName;
                if (card.descText != null) card.descText.text = data.Description;
                card.button.onClick.RemoveAllListeners();
                card.button.onClick.AddListener(() => _onChosen?.Invoke(data));
            }
        }
       public void Hide()=>gameObject.SetActive(false);
    }
    [Serializable]
    public class Card
    {
        public Button button;
        public Image icon;
        public TMP_Text nameText;
        public TMP_Text descText;
    }
}

