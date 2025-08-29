using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemCategory
{
    public int id;
    public int spriteId;
    public string itemCategoryName;
    public List<Item> items;
    public GameObject buttonsGameObject;
    public Dropdown.OptionData dropdownOption;
    public Sprite sprite;
    public string _id;

    public ItemCategory(string itemCategoryName, Sprite sprite, int spriteIndex, string _id)
    {
        this.itemCategoryName = itemCategoryName;
        this.sprite = sprite;
        this.spriteId = spriteIndex;
        items = new List<Item>();
        this._id = _id;

        //buttonsGameObject = GameObject.Instantiate(ApplicationManager.Instance.itemListButtons, ApplicationManager.Instance.itemCategoriesContainer.transform);
        //buttonsGameObject.GetComponent<ItemCategoryButtonsReference>().itemCategory = this;
        //buttonsGameObject.GetComponent<ItemCategoryButtonsReference>().buttonName.text = itemCategoryName;

        ApplicationManager.Instance.itemCategories.Add(this);

        dropdownOption = new Dropdown.OptionData(itemCategoryName);

        //ApplicationManager.Instance.targetItemDropdown.options.Add(dropdownOption);
    }

    public ItemCategory(string itemCategoryName, int spriteIndex, string _id)
    {
        this.itemCategoryName = itemCategoryName;
        this.spriteId = spriteIndex;
        items = new List<Item>();
        this._id = _id;
    }

    public void DeleteItemCategory()
    {
        foreach (Item item in items)
        {
            GameObject.Destroy(item.gameObject);
        }

        ApplicationManager.Instance.targetItemDropdown.options.Remove(dropdownOption);

        GameObject.Destroy(buttonsGameObject);
        ApplicationManager.Instance.itemCategories.Remove(this);
    }
}
