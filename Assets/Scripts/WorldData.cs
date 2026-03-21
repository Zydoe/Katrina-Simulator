using UnityEngine;

public static class WorldData
{
   public static bool testingMode = false;
   //Pets
   public static bool peppaInside = false;
   public static string lastScene;
   public static int skittlesLocation;
   public static bool hasBeenOutside = false;
   public static bool peppaBowlIsFull;

   //Clothes
   public static bool[] clothes; //WHICH CLOTHES SHOULD STILL BE ON THE GROUND
   public static bool laundryFinished;
   public static ItemData[] itemsInLaundry;
   public static Container dresser;

   //Player
   public static Inventory inventory;

   //InputSettings
   public static KeyCode keyInteract = KeyCode.E;

   public static void Reset(){
      peppaInside = false;
      lastScene = "Bedroom";
      skittlesLocation = 0;
      hasBeenOutside = false;
      inventory = new Inventory();
      peppaBowlIsFull = false;
      clothes = new bool[6];
      itemsInLaundry = new ItemData[6];
      laundryFinished = true;
      dresser = new Container();
   }
   public static bool hasTreat(){
      for(int i=0;i<inventory.numItems;i++){
         if(inventory.items[i].itemName == "Treat"){
            return true;
         }
      }
      return false;
   }
}