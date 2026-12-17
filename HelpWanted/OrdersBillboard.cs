using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Menus;
using StardewValley.Quests;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace HelpWanted
{
    public class OrdersBillboard : Billboard
    {
        public static List<ClickableTextureComponent> ccList = new();
        public static Dictionary<int, IQuestData> questDict = new();
        public static Rectangle boardRect = new Rectangle(78 * 4, 58 * 4, 184 * 4, 96 * 4);
        public static int ccIndex = -4200;
        public Texture2D billboardTexture;

        public static int showingQuest;
        public static Billboard questBillboard;

        public string hoverTitle = "";
        public string hoverText = "";

        public OrdersBillboard() : base(true)
        {
            billboardTexture = Game1.temporaryContent.Load<Texture2D>("LooseSprites\\Billboard");
            questBillboard = null;
            if (ModEntry.questList.Count > 0)
            {
                ccList.Clear();
                questDict.Clear();
                List<IQuestData> quests = ModEntry.questList;
                int bufferX = 100;
                int bufferY = 50;
                int cols = 10;
                int rows = 5;
                int boardWidth = boardRect.Width - bufferX;
                int boardHeight = boardRect.Height - bufferY;
                List<Point> list = new();
                for(int x = 0; x < cols; x++)
                {
                    for (int y = 0; y < rows; y++)
                    {
                        list.Add(new(x, y));
                    }
                }
                for (int i = list.Count - 1; i > 0; i--)
                {
                    int j = Game1.random.Next(i + 1);
                    (list[i], list[j]) = (list[j], list[i]);
                }

                for (int i = 0; i < quests.Count && i < list.Count; i++)
                {
                    Point size = new Point((int)(quests[i].padTexture.Width * ModEntry.Config.NoteScale), (int)(quests[i].padTexture.Height * ModEntry.Config.NoteScale));
                    int x = boardRect.X + bufferX / 2 + list[i].X * boardWidth / cols + boardWidth / cols / 2 - size.X / 2;
                    int y = boardRect.Y + bufferY / 2 + list[i].Y * boardHeight / rows + boardHeight / rows / 2 - size.Y / 2;
                    Rectangle bounds = new Rectangle(xPositionOnScreen + x + Game1.random.Next(-ModEntry.Config.RandomOffset, ModEntry.Config.RandomOffset), yPositionOnScreen + y + Game1.random.Next(-ModEntry.Config.RandomOffset, ModEntry.Config.RandomOffset), size.X, size.Y);
                    
                    ccList.Add(new ClickableTextureComponent(bounds, quests[i].padTexture, new Rectangle(0,0, quests[i].padTexture.Width, quests[i].padTexture.Height), ModEntry.Config.NoteScale) 
                    { 
                        myID = ccIndex - i,
                        leftNeighborID = i > 0 ? ccIndex - i + 1 : -1,
                        rightNeighborID = i < quests.Count - 1 ? ccIndex - i  - 1 : -1
                    });
                    questDict[ccIndex - i] = quests[i];
                }
                //ccList.Sort((a, b) =>
                //{
                //    return a.bounds.Y.CompareTo(b.bounds.Y);
                //});
                //ModEntry.questList.Clear();
            }
            exitFunction = delegate ()
            {
                if (questBillboard is not null)
                    Game1.activeClickableMenu = new OrdersBillboard();
            };
            populateClickableComponentList();
        }



        public override void performHoverAction(int x, int y)
        {
            if(questBillboard is not null)
            {
                questBillboard.performHoverAction(x, y);
                return;
            }
            hoverTitle = "";
            hoverText = "";
            foreach (var cc in ccList)
            {
                //cc.tryHover(x, y);
                if (cc.containsPoint(x, y))
                {
                    hoverTitle = questDict[cc.myID].quest.questTitle;
                    hoverText = questDict[cc.myID].quest.currentObjective;
                    break;
                }
            }

        }
        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            if(questBillboard is null)
            {
                foreach (var cc in ccList)
                {
                    if (cc.containsPoint(x, y))
                    {
                        if (questDict[cc.myID].acceptable)
                        {
                            Game1.netWorldState.Value.SetQuestOfTheDay(questDict[cc.myID].quest);
                            showingQuest = cc.myID;
                            questBillboard = new Billboard(true);
                        }
                        return;
                    }
                }
                var method = AccessTools.Method(typeof(IClickableMenu), nameof(IClickableMenu.receiveLeftClick));
                var ftn = method.MethodHandle.GetFunctionPointer();
                var func = (Action<int, int, bool>)Activator.CreateInstance(typeof(Action<int, int, bool>), this, ftn);
                func.Invoke(x, y, playSound);
            }
            else
            {
                questBillboard.receiveLeftClick(x, y, playSound);
            }
        }
        public override bool readyToClose()
        {
            if(questBillboard is not null)
            {
                questBillboard = null;
                return false;
            }
            return true;
        }

        public override void applyMovementKey(int direction)
        {
            if(questBillboard is null)
            {
                base.applyMovementKey(direction);
            }
            else
            {
                questBillboard.applyMovementKey(direction);
            }
        }
        public override void automaticSnapBehavior(int direction, int oldRegion, int oldID)
        {
            if(questBillboard is null)
            {
                base.automaticSnapBehavior(direction, oldRegion, oldID);
            }
            else
            {
                questBillboard.automaticSnapBehavior(direction, oldRegion, oldID);
            }
        }

        public override void snapToDefaultClickableComponent()
        {
            if (questBillboard is null)
            {
                base.snapToDefaultClickableComponent();
                currentlySnappedComponent = getComponentWithID(ccIndex);
                snapCursorToCurrentSnappedComponent();
            }
            else
            {
                questBillboard.snapToDefaultClickableComponent();
            }
        }

        public override void draw(SpriteBatch b)
        {
            if(questBillboard is not null)
            {
                questBillboard.draw(b);
                return;
            }
            b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.75f);
            b.Draw(billboardTexture, new Vector2(xPositionOnScreen, yPositionOnScreen), new Rectangle(0, 0, 338, 198), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);

            if (!ccList.Any())
            {
                b.DrawString(Game1.dialogueFont, Game1.content.LoadString("Strings\\UI:Billboard_NothingPosted"), new Vector2(xPositionOnScreen + 384, yPositionOnScreen + 320), Game1.textColor);
            }
            else
            {
                for (int i = ccList.Count - 1; i>=0; i--)
                {
                    var c = ccList[i];
                    var q = questDict[c.myID];
                    c.draw(b, q.padColor, 1);
                    b.Draw(q.pinTexture, c.bounds, q.iconSource, q.pinColor);
                    if (q.icon is not null)
                    {
                        b.Draw(q.icon, new Vector2(c.bounds.Right - q.iconSource.Width * q.iconScale, c.bounds.Bottom - q.iconSource.Height * q.iconScale), q.iconSource, q.iconColor, 0, Vector2.Zero, q.iconScale, SpriteEffects.FlipHorizontally, 1);
                    }
                }
            }
            if (upperRightCloseButton != null && shouldDrawCloseButton())
            {
                upperRightCloseButton.draw(b);
            }
            if (hoverText?.Length > 0)
            {
                drawHoverText(b, hoverText, Game1.smallFont, 0, 0, -1, (hoverTitle.Length > 0) ? hoverTitle : null);
            }
            var method = AccessTools.Method(typeof(IClickableMenu), nameof(IClickableMenu.draw), new Type[] { typeof(SpriteBatch) });
            var ftn = method.MethodHandle.GetFunctionPointer();
            var func = (Action<SpriteBatch>)Activator.CreateInstance(typeof(Action<SpriteBatch>), this, ftn);
            func.Invoke(b);
            Game1.mouseCursorTransparency = 1f;
            drawMouse(b, false, -1);
        }
    }
}