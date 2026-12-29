using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HelpWanted
{
    public class OrdersBillboard : Billboard
    {
        public static List<ClickableTextureComponent> ccList = new();
        public static Rectangle boardRect = new Rectangle(78 * 4, 58 * 4, 184 * 4, 96 * 4);
        public static int ccIndex = -4200;
        public static Dictionary<int, IQuestData> questDict = new();
        public static List<Vector2> slotList;
        public Texture2D billboardTexture;

        public static int showingQuest;
        public static Billboard questBillboard;

        public string hoverTitle = "";
        public string hoverText = "";

        public OrdersBillboard() : base(true)
        {
            if(slotList == null)
            {
                slotList = new();
                int bufferX = 100;
                int bufferY = 50;
                int cols = 10;
                int rows = 5;
                int boardWidth = boardRect.Width - bufferX;
                int boardHeight = boardRect.Height - bufferY;
                for (int x = 0; x < cols; x++)
                {
                    for (int y = 0; y < rows; y++)
                    {
                        slotList.Add(new(boardRect.X + bufferX / 2 + x * boardWidth / cols + boardWidth / cols / 2 + Game1.random.Next(-ModEntry.Config.RandomOffset, ModEntry.Config.RandomOffset), boardRect.Y + bufferY / 2 + y * boardHeight / rows + boardHeight / rows / 2 + Game1.random.Next(-ModEntry.Config.RandomOffset, ModEntry.Config.RandomOffset)));
                    }
                }
                for (int i = slotList.Count - 1; i > 0; i--)
                {
                    int j = Game1.random.Next(i + 1);
                    (slotList[i], slotList[j]) = (slotList[j], slotList[i]);
                }
            }

            billboardTexture = Game1.temporaryContent.Load<Texture2D>("LooseSprites\\Billboard");
            questBillboard = null;
            if (ModEntry.questList.Count > 0)
            {
                questDict.Clear();
                ccList.Clear();
                for (int i = 0; i < ModEntry.questList.Count && i < slotList.Count; i++)
                {
                    questDict[ccIndex - i] = ModEntry.questList[i];
                }
                ModEntry.questList.Clear();
            }
            SetQuestCCs();
            exitFunction = delegate ()
            {
                if (questBillboard is not null)
                    Game1.activeClickableMenu = new OrdersBillboard();
            };
            populateClickableComponentList();
        }

        private void SetQuestCCs()
        {
            ccList.Clear();
            foreach(var kvp in questDict)
            {
                var i = ccIndex - kvp.Key;
                Point size = new Point((int)(kvp.Value.padTexture.Width * ModEntry.Config.NoteScale), (int)(kvp.Value.padTexture.Height * ModEntry.Config.NoteScale));
                int x = (int)(slotList[i].X - size.X / 2f);
                int y = (int)(slotList[i].Y - size.Y / 2f);
                Rectangle bounds = new Rectangle(xPositionOnScreen + x, yPositionOnScreen + y, size.X, size.Y);

                ccList.Add(new ClickableTextureComponent(bounds, kvp.Value.padTexture, new Rectangle(0, 0, kvp.Value.padTexture.Width, kvp.Value.padTexture.Height), ModEntry.Config.NoteScale)
                {
                    myID = kvp.Key,
                    leftNeighborID = i > 0 ? kvp.Key + 1 : -1,
                    rightNeighborID = i < questDict.Count - 1 ? kvp.Key - 1 : -1
                });
            }
        }

        public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
        {
            SetQuestCCs();
            base.gameWindowSizeChanged(oldBounds, newBounds);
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
            bool drawAllStars = Game1.stats.Get("BillboardQuestsDone") % 3U == 0U && Game1.questOfTheDay != null && Game1.questOfTheDay.completed.Value;
            int j = 0;
            while ((long)j < (long)((ulong)(drawAllStars ? 3U : (Game1.stats.Get("BillboardQuestsDone") % 3U))))
            {
                b.Draw(billboardTexture, Position + new Vector2((float)(18 + 12 * j), 36f) * 4f, new Rectangle?(new Rectangle(140, 397, 10, 11)), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.6f);
                j++;
            }
            if (!ccList.Any())
            {
                b.DrawString(Game1.dialogueFont, Game1.content.LoadString("Strings\\UI:Billboard_NothingPosted"), new Vector2(xPositionOnScreen + 384, yPositionOnScreen + 320), Game1.textColor);
            }
            else
            {
                for (int i = ccList.Count - 1; i>=0; i--)
                {
                    var cc = ccList[i];
                    var q = questDict[cc.myID];
                    cc.draw(b, q.padColor, 1);
                    b.Draw(q.pinTexture, cc.bounds, q.iconSource, q.pinColor);
                    if (q.icon is not null)
                    {
                        b.Draw(q.icon, new Vector2(cc.bounds.Right - q.iconSource.Width * q.iconScale + q.iconOffset.X, cc.bounds.Bottom - q.iconSource.Height * q.iconScale + q.iconOffset.Y), q.iconSource, q.iconColor, 0, Vector2.Zero, q.iconScale, SpriteEffects.FlipHorizontally, 1);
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