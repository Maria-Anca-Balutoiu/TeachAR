using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class CursorManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    /* === OK === */
    void Update()
    {
        {
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit[] hits = Physics.RaycastAll(ray, 1000);

			if (!IsPointerOverIgnorableUIObject())
			{
				if (Input.GetMouseButtonDown(1))
				{
					Publisher<RightClickEvent>.Instance.NotifyListener(new RightClickEvent());
				}

				RaycastHit bestHit = new RaycastHit();

				foreach (string tag in ApplicationManager.hoverableEntities)
				{
					bool found = false;

					foreach (RaycastHit hit in hits)
					{
						if (hit.transform.gameObject.tag == tag)
						{
							bestHit = hit;
							found = true;
							break;
						}
					}

					if (found)
					{
						break;
					}
				}

				if (bestHit.transform)
				{
					ApplicationManager.Instance.mousePositionWorld = new Vector2(bestHit.point.x, bestHit.point.z);

					/* Handle click event on the objects in scene */
					if (Input.GetMouseButtonDown(0))
					{
						if (bestHit.transform.gameObject.tag == "Junction")
						{
							Junction junction = bestHit.transform.gameObject.GetComponent<JunctionReference>().junction;
							Publisher<JunctionLeftClickEvent>.Instance.NotifyListener(new JunctionLeftClickEvent(junction));
						}
						else if (bestHit.transform.gameObject.tag == "Wall")
						{
							Wall wall = bestHit.transform.gameObject.GetComponent<WallReference>().wall;
							Vector2 position = PointOnLineClosestToAnotherPoint(wall.junctionOne.position, wall.junctionTwo.position, new Vector2(bestHit.point.x, bestHit.point.z));

							if (ApplicationManager.Instance.windowCurr != null)
							{
								Publisher<WallLeftClickEvent>.Instance.NotifyListener(new WallLeftClickEvent(wall, position, ApplicationManager.Instance.windowCurr.gameObject));
							}

							if (ApplicationManager.Instance.doorCurr != null)
							{
								Publisher<WallLeftClickEvent>.Instance.NotifyListener(new WallLeftClickEvent(wall, position, ApplicationManager.Instance.doorCurr.gameObject));
							}
                        }
						else if (bestHit.transform.gameObject.tag == "Ground")
                        {
							Vector2 position = new Vector2(bestHit.point.x, bestHit.point.z);
							Publisher<GroundLeftClickEvent>.Instance.NotifyListener(new GroundLeftClickEvent(position));
						}
						else if (bestHit.transform.gameObject.tag == "Door")
						{
							if (ApplicationManager.Instance.windowCurr == null)
							{
								Door door = bestHit.transform.gameObject.GetComponent<DoorReference>().door;
								ApplicationManager.Instance.doorCurr = door;

                                if (ApplicationManager.Instance.drawGraph == true)
								{
                                    Publisher<DoorLeftClickEvent>.Instance.NotifyListener(new DoorLeftClickEvent(door));
                                }
								else
								{ 
									if (ApplicationManager.Instance.reselectPlacement == false)
									{
										ApplicationManager.Instance.reselect = true;
									}

                                    bestHit.transform.gameObject.tag = "Item";
                                    ApplicationManager.Instance.oldPosition = bestHit.transform.position;
                                    ApplicationManager.Instance.tempPosition = bestHit.transform.position;
                                    ApplicationManager.Instance.oldRotation = bestHit.transform.rotation;
                                    FloorList.Instance.doorMenu.gameObject.SetActive(true);
                                    Publisher<DoorLeftClickReselectEvent>.Instance.NotifyListener(new DoorLeftClickReselectEvent(door));
                                }
								
							}
                        }
						else if (bestHit.transform.gameObject.tag == "Window")
						{
							if (ApplicationManager.Instance.doorCurr == null)
							{
								Window window = bestHit.transform.gameObject.GetComponent<WindowReference>().window;
								ApplicationManager.Instance.windowCurr = window;

								if (ApplicationManager.Instance.drawGraph == false)
								{
									if (ApplicationManager.Instance.reselectPlacement == false)
									{
										ApplicationManager.Instance.reselect = true;
									}

                                    bestHit.transform.gameObject.tag = "Item";
                                    Publisher<WindowLeftClickEvent>.Instance.NotifyListener(new WindowLeftClickEvent(window));
                                    FloorList.Instance.windowMenu.gameObject.SetActive(true);
                                }
                            }
						}
						else if (bestHit.transform.gameObject.tag == "Stairs" || bestHit.transform.gameObject.tag == "Elevator" ||
                            bestHit.transform.gameObject.tag == "ControlPoint" || bestHit.transform.gameObject.tag == "InterestPoint")
                        {
                            Item item = bestHit.transform.gameObject.GetComponent<ItemReference>().item;
                            ApplicationManager.Instance.itemCurr = item;
                            ApplicationManager.Instance.itemCategoryCurr = item.itemCategory;

							if (ApplicationManager.Instance.drawGraph == true)
							{
                                Publisher<ItemLeftClickEvent>.Instance.NotifyListener(new ItemLeftClickEvent(item));
                            }
							else
                            {
                                if (ApplicationManager.Instance.reselectPlacement == false)
                                {
                                    ApplicationManager.Instance.reselect = true;
                                }

                                bestHit.transform.gameObject.tag = "Item";
								ApplicationManager.Instance.oldPosition = bestHit.transform.position;
								ApplicationManager.Instance.oldRotation = bestHit.transform.rotation;
                                Publisher<ItemLeftClickReselectEvent>.Instance.NotifyListener(new ItemLeftClickReselectEvent(item));
							}
                        }
                    }
                    /* Handle hover events over objects in scene */
                    else
                    {
                        if (bestHit.transform.gameObject.tag == "Junction")
						{
							Junction junction = bestHit.transform.gameObject.GetComponent<JunctionReference>().junction;
							Publisher<JunctionHoverEvent>.Instance.NotifyListener(new JunctionHoverEvent(junction));
						}
						else if (bestHit.transform.gameObject.tag == "Wall")
						{
							Wall wall = bestHit.transform.gameObject.GetComponent<WallReference>().wall;
							Vector2 position = PointOnLineClosestToAnotherPoint(wall.junctionOne.position, wall.junctionTwo.position, new Vector2(bestHit.point.x, bestHit.point.z));
							Publisher<WallHoverEvent>.Instance.NotifyListener(new WallHoverEvent(wall, position));
						}
						else if (bestHit.transform.gameObject.tag == "Ground")
                        {
                            Vector2 position = new Vector2(bestHit.point.x, bestHit.point.z);
                            Publisher<GroundHoverEvent>.Instance.NotifyListener(new GroundHoverEvent(position));
						}
                        else if (bestHit.transform.gameObject.tag == "Stairs" || bestHit.transform.gameObject.tag == "Elevator" ||
                            bestHit.transform.gameObject.tag == "ControlPoint" || bestHit.transform.gameObject.tag == "InterestPoint" ||
                            bestHit.transform.gameObject.tag == "Door" || bestHit.transform.gameObject.tag == "Window")
                        {
                            Vector2 position = new Vector2(bestHit.point.x, bestHit.point.z);
                            Publisher<ItemHoverEvent>.Instance.NotifyListener(new ItemHoverEvent(position));
                        }
                    }
				}
			}
		}

		/* Delete items from scene */
		if (EventSystem.current.currentSelectedGameObject == null ||
				(EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() == null &&
				EventSystem.current.currentSelectedGameObject.GetComponent<InputField>() == null))
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				ApplicationManager.Instance.reselect = false;
				ApplicationManager.Instance.reselectPlacement = false;

				if (ApplicationManager.Instance.doorCurr != null)
				{
					for (int i = 0; i < ApplicationManager.Instance.doors.Count; i++)
					{
						if (ApplicationManager.Instance.doors[i] == ApplicationManager.Instance.doorCurr)
						{
							PlaceDoorsState.Instance.RecreateWalls();
							Publisher<RightClickEvent>.Instance.NotifyListener(new RightClickEvent());
							Destroy(ApplicationManager.Instance.doors[i].gameObject);

							for (int j = 0; j < ApplicationManager.Instance.edges.Count; j++)
							{
								if ((ApplicationManager.Instance.edges[j].positionOne == ApplicationManager.Instance.doors[i].position &&
									ApplicationManager.Instance.edges[j].floorOne == int.Parse(ApplicationManager.Instance.doors[i].floor)) ||
									(ApplicationManager.Instance.edges[j].positionTwo == ApplicationManager.Instance.doors[i].position &&
									ApplicationManager.Instance.edges[j].floorTwo == int.Parse(ApplicationManager.Instance.doors[i].floor)))
								{
									Destroy(ApplicationManager.Instance.edges[j].gameObject);
									ApplicationManager.Instance.edges.RemoveAt(j);
									j -= 1;
								}
							}

							ApplicationManager.Instance.graph.DeleteNode(ApplicationManager.Instance.doors[i].position,
								int.Parse(ApplicationManager.Instance.doors[i].floor));
							ApplicationManager.Instance.doors.RemoveAt(i);
							ApplicationManager.Instance.doorCurr = null;
							break;
						}
					}
				}

				if (ApplicationManager.Instance.windowCurr != null)
				{
					for (int i = 0; i < ApplicationManager.Instance.windows.Count; i++)
					{
						if (ApplicationManager.Instance.windows[i] == ApplicationManager.Instance.windowCurr)
						{
							PlaceWindowsState.Instance.RecreateWalls();
							Publisher<RightClickEvent>.Instance.NotifyListener(new RightClickEvent());
							Destroy(ApplicationManager.Instance.windows[i].gameObject);
							ApplicationManager.Instance.windows.RemoveAt(i);
							ApplicationManager.Instance.windowCurr = null;
							break;
						}
					}
				}

				if (ApplicationManager.Instance.itemCurr != null)
				{
					for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
					{
						if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName)
						{
							bool toRemove = false;

							for (int j = 0; j < ApplicationManager.Instance.itemCategories[i].items.Count; j++)
							{
								if (ApplicationManager.Instance.itemCategories[i].items[j] == ApplicationManager.Instance.itemCurr)
								{
									Publisher<RightClickEvent>.Instance.NotifyListener(new RightClickEvent());
									Destroy(ApplicationManager.Instance.itemCategories[i].items[j].gameObject);

									for (int k = 0; k < ApplicationManager.Instance.edges.Count; k++)
									{
										if ((ApplicationManager.Instance.edges[k].positionOne == ApplicationManager.Instance.itemCategories[i].items[j].position &&
											ApplicationManager.Instance.edges[k].floorOne == int.Parse(ApplicationManager.Instance.itemCategories[i].items[j].floor)) ||
											(ApplicationManager.Instance.edges[k].positionTwo == ApplicationManager.Instance.itemCategories[i].items[j].position &&
											ApplicationManager.Instance.edges[k].floorTwo == int.Parse(ApplicationManager.Instance.itemCategories[i].items[j].floor)))
										{
											Destroy(ApplicationManager.Instance.edges[k].gameObject);
											ApplicationManager.Instance.edges.RemoveAt(k);
											k -= 1;
										}
									}

									ApplicationManager.Instance.graph.DeleteNode(ApplicationManager.Instance.itemCategories[i].items[j].position,
										int.Parse(ApplicationManager.Instance.itemCategories[i].items[j].floor));
									ApplicationManager.Instance.itemCategories[i].items.RemoveAt(j);
									ApplicationManager.Instance.itemCurr = null;
									ApplicationManager.Instance.itemCategoryCurr = null;
									ApplicationManager.Instance.reselectPlacement = false;
									toRemove = true;

									if (ApplicationManager.Instance.itemCategories[i].items.Count == 0)
									{
										ApplicationManager.Instance.itemCategories.RemoveAt(i);
									}

									break;
								}
							}

							if (toRemove == true)
							{
								break;
							}
						}
					}
				}

				ApplicationManager.Instance.oldPosition = Vector3.zero;
				ApplicationManager.Instance.tempPosition = Vector3.zero;
				ApplicationManager.Instance.oldForward = Vector3.forward;
				ApplicationManager.Instance.oldRotation = Quaternion.identity;
			}
		}
    }

	private bool IsPointerOverIgnorableUIObject()
	{
		PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
		eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);

		List<RaycastResult> results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventDataCurrentPosition, results);

		results.RemoveAll(item => item.gameObject.tag == "IgnoreUI");

		return results.Count > 0;
	}

	private Vector2 PointOnLineClosestToAnotherPoint(Vector2 linePoint1, Vector2 linePoint2, Vector2 otherPoint)
    {
		//Vector2 deltaLine = linePoint2 - linePoint1;
		//Vector2 deltaPerp = otherPoint - linePoint1;

		//return Vector2.Lerp(linePoint1, linePoint2, Vector2.Dot(deltaLine, deltaPerp) / Vector2.Dot(deltaLine, deltaLine));
		//return linePoint1 + deltaLine * Vector2.Dot(deltaLine, deltaPerp) / Vector2.Dot(deltaLine, deltaLine);

		return linePoint1 + VectorProjection(otherPoint - linePoint1, linePoint2 - linePoint1);
	}

	private Vector2 VectorProjection(Vector2 projectionOf, Vector2 projectionOn)
    {
		return projectionOn * Vector2.Dot(projectionOf, projectionOn) / Vector2.Dot(projectionOn, projectionOn);
	}
}
