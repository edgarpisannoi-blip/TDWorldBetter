using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class TowerPlacer : MonoBehaviour
{
    public Tilemap placementMap; //Define tiles for tower placement
    public Tilemap nonPlaceableMap;

    public GameObject ghostPrefab; //Define a place to build the tower with help of a ghost sprite (Green/Red)

    private HashSet<Vector3Int> occupiedTiles = new HashSet<Vector3Int>(); //if place is alreade occupied, we can't place another tower there
    private GameObject ghostInstance; //Green instance to give access for building the ghost tower

    void Update()
    {
        HandlePlacementHover(); //call method
        HandlePlacementClick(); //call method
    }

    void HandlePlacementHover() 
    {
        if (TowerSelectionUI.SelectedTowerPrefab == null) //if there is no tower selected, we don't need to show the ghost sprite
        {
            if (ghostInstance != null) //if there is a ghost sprite, we need to destroy it
                Destroy(ghostInstance);
               return;
        }

        if (ghostInstance == null) //if there is no ghost sprite, we need to create one
            ghostInstance = Instantiate(ghostPrefab); //create a ghost sprite

        ghostInstance.GetComponent<SpriteRenderer>().sprite = TowerSelectionUI.SelectedTowerPrefab.GetComponent<SpriteRenderer>().sprite; //set the ghost sprite to the selected tower sprite

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //get the mouse position in world coordinates
        mouseWorldPos.z = 0; //set the z position to 0

        Vector3Int cellPos = placementMap.WorldToCell(mouseWorldPos); //get the cell position of the mouse in the tilemap coordinates

        Vector3 worldCenter = placementMap.GetCellCenterWorld(cellPos); //get the world position of the center of the cell, so we can place the ghost sprite in the center of the cell
        worldCenter.z = 0; //set the z position to 0

        ghostInstance.transform.position = worldCenter + new Vector3(0, placementMap.cellSize.y * 0.25f); //offset the ghost sprite upwards to align it better with the tower's base

        bool valid = placementMap.HasTile(cellPos) && !occupiedTiles.Contains(cellPos); //check if the cell has a tile in the placement map and is not occupied by another tower

        ghostInstance.GetComponent<GhostTower>().SetValid(valid); //set the ghost sprite color based on whether the placement is valid or not (green for valid, red for invalid)
    }


    void HandlePlacementClick() //handle the logic for placing a tower when the player clicks
    {
        if (!Input.GetMouseButtonDown(0)) return; //only proceed if the left mouse button was clicked
        if (TowerSelectionUI.SelectedTowerPrefab == null) return; //if there is no tower selected, we can't place a tower

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) //check if the mouse is over a UI element, if it is, we don't want to place a tower
            return;


        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //get the mouse position in world coordinates
        mouseWorldPos.z = 0; //set the z position to 0

        Vector3Int cellPos = placementMap.WorldToCell(mouseWorldPos); //get the cell position of the mouse in the tilemap coordinates, so we can determine where to place the tower

        if (!placementMap.HasTile(cellPos)) return; //if the cell does not have a tile in the placement map, we can't place a tower there
        if (occupiedTiles.Contains(cellPos)) return; //if the cell is already occupied by another tower, we can't place a tower there

        Instantiate(TowerSelectionUI.SelectedTowerPrefab, ghostInstance.transform.position, Quaternion.identity); //instantiate the selected tower prefab at the position of the ghost sprite, with no rotation

        CoinManager.instance.UpdateCoins(-TowerSelectionUI.SelectedTowerPrefab.GetComponent<Tower>().towerPrice);

        TowerSelectionUI.SelectedTowerPrefab = null; //reset the selected tower prefab to null, so we don't accidentally place multiple towers with one click

        occupiedTiles.Add(cellPos); //add the cell position to the set of occupied tiles, so we know that there is now a tower occupying that cell
    }
}
