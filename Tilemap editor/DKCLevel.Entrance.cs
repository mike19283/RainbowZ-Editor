using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public partial class DKCLevel
    {
        public List<Entrance> entrances = new List<Entrance>();
        public List<VerticalCamera> verticalCameras = new List<VerticalCamera>();
        public bool autoconnectVertical = false;
        public Dictionary<string, int> vCamAbsolute = new Dictionary<string, int>();

        public List<Entrance> GetEntrancesByLevel()
        {
            Entrance.GetGraphic();

            Entrance.counter = 0;
            List<Entrance> @return = new List<Entrance>();
            for (int i = 1; i < 0xe5; i++)
            {
                if (!rom.isBonus.ContainsKey(levelCode))
                {

                    var entrance = rom.levelNameByCode[i];
                    var index = i * 4;
                    var offset = 0xBCBEF0 + index;
                    bool checkpoint = entrance.Contains("Save");
                    if (checkpoint && Global.bindCheckpoints)
                        continue;
                    if (i == 0x16 && Global.bind1_1)
                        continue;
                    if (levelCode != 0x6d && entrance.Contains("- Bonus") || entrance.Contains("Kong's Cabin") || entrance.Contains("empty") || entrance.Contains("empty") || entrance.Contains("full"))
                        continue;
                    if (entrance.Contains(lvlName))
                    {
                        // i == code
                        @return.Add(new Entrance(offset, rom, this, i));
                    }

                }
                else
                {
                    string str = lvlName;
                    var entrance = rom.levelNameByCode[i];
                    var index = i * 4;
                    var offset = 0xBCBEF0 + index;
                    bool checkpoint = entrance.Contains("Save");
                    if (checkpoint && Global.bindCheckpoints)
                        continue;
                    if (i == 0x16 && Global.bind1_1)
                        continue;
                    if (levelCode != 0x6d && !entrance.Contains("- Bonus") || entrance.Contains("Kong's Cabin") || entrance.Contains("empty") || entrance.Contains("empty") || entrance.Contains("full"))
                        continue;
                    if (i == levelCode)
                    {
                        // i == code
                        @return.Add(new Entrance(offset, rom, this, i));
                    }


                }
            }

            //@return.Add(new Entrance(offset, rom, this, i));
            switch (levelCode)
            {
                case 0xe0:
                    @return.Add(BossEntrance(0xe0));
                    break;
                case 0xe1:
                    @return.Add(BossEntrance(0xe1));
                    break;
                case 0xe2:
                    @return.Add(BossEntrance(0xe2));
                    break;
                case 0xe3:
                    @return.Add(BossEntrance(0xe3));
                    break;
                case 0xe4:
                    @return.Add(BossEntrance(0xe4));
                    break;
                case 0xe5:
                    @return.Add(BossEntrance(0xe5));
                    break;
                case 0x47:
                    @return.Add(BossEntrance(0x47));
                    break;
                case 0x4c:
                    @return.Add(BossEntrance(0x4c));
                    break;
                case 0x5c:
                    @return.Add(BossEntrance(0x5c));
                    break;
                case 0x6c:
                    @return.Add(BossEntrance(0x6c));
                    break;
                case 0xd2:
                    @return.Add(BossEntrance(0xd2));
                    break;
                case 0xd3:
                    @return.Add(BossEntrance(0xd3));
                    break;
                case 0x34:
                    @return.Add(BossEntrance(0x34));
                    break;
                default:
                    break;
            }
            return @return;
        }

        private Entrance BossEntrance(int code)
        {
            var offset = 0xBCBEF0 + code * 4;

            return new Entrance(offset, rom, this, code);
        }

        public void WriteEntrancesToROM()
        {
            foreach (var entrance in entrances)
            {
                int address = entrance.address;
                rom.Write16(address + 0, entrance.x);
                rom.Write16(address + 2, entrance.y);

            }
        }
        private List<VerticalCamera> GetVerticalCameras()
        {
            List<VerticalCamera> @return = new List<VerticalCamera>();
            if (rom.IsVertical(levelCode))
            {
                verticalCameras = new List<VerticalCamera>();


                int offset;
                if (levelCode == 0x6d)
                {
                    offset = 0xb35f;
                } else
                {
                    offset = 0xab8c;
                }
                int start = rom.verticalCameraStart[levelCode];
                int end = rom.verticalCameraEnd[levelCode];
                string temp = "";
                for (int i = start, j = 0; i <= end; i += 2, j++)
                {
                    int prevPointerAddress = 0xb80000 + offset + i - 2;
                    int prevPointer = rom.Read16(prevPointerAddress);
                    int pointerAddress = 0xb80000 + offset + i;
                    int pointer = rom.Read16(pointerAddress);
                    int nextAddress = 0xb80000 + offset + i + 2;
                    int nextPointer = rom.Read16(nextAddress);
                    if (pointer == nextPointer)
                    {
                        break;
                    }
                    var vc = new VerticalCamera(offset, rom, this, j, i, i + 2, pointerAddress, nextAddress, prevPointer, prevPointerAddress);
                    //var vc = new VerticalCamera(offset, rom, this, j, poi, nextPointer);
                    @return.Add(vc);
                    //temp += $"{i.ToString("X2")}: {vc} Pointer {pointer.ToString("X")}\n";
                    temp += $"{i.ToString("X2")}: {vc}\n";
                }
                //Clipboard.SetText(temp);

                for (int i = 0; i < @return.Count; i++)
                {
                    var vCam = @return[i];
                    foreach (var connection in vCam.vConnections)
                    {
                        if (!connection.relative)
                        {
                            for (int j = 0; j < @return.Count; j++)
                            {
                                var vCam2 = @return[j];
                                if (vCam2.absoluteIndex == connection.nextIndex)
                                {
                                    string key = $"{i.ToString("X")},{connection.connectionIndex.ToString("X")}";

                                    vCamAbsolute[key] = j;
                                    connection.nextIndex = j;
                                }
                            }
                        }
                    }
                }

            }


            return @return;
        }
        public void WriteVcamsToROM()
        {
            if (!rom.IsVertical(levelCode))
                return;

            foreach (var vcam in verticalCameras)
            {
                for (int i = 0; i < vcam.vConnections.Count; i++)
                {
                    if (!vcam.vConnections[i].relative)
                    {
                        //vcam.vConnections.RemoveAt(i);
                    }
                }
            }

            int size = SizeOfVerticalCameras();
            string sizeStr = $"Size is { size.ToString("X")}.";
            //MessageBox.Show(sizeStr);
            if (!CheckSizeOfVerticalCameras())
            {
                string str = $"Size is potentially too big. Size is {size.ToString("X")}. Continue?";
                if (MessageBox.Show(str, "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.No)
                {
                    return;
                }
            }


            if (true)
            {
                // Write new pointers
                int offset;
                if (levelCode == 0x6d)
                {
                    offset = 0xb35f;
                }
                else
                {
                    offset = 0xab8c;
                }
                // Start at first pointr per level
                int start = rom.verticalCameraStart[levelCode];
                int end = rom.verticalCameraEnd[levelCode];
                int startAddress = 0xb80000 + offset + start;
                int endAddress = 0xb80000 + offset + end;
                int pointer = rom.Read16(startAddress);
                for (int i = 0; i < verticalCameras.Count; i++)
                {
                    var cam = verticalCameras[i];
                    cam.address = 0xb80000 + pointer + offset;

                    rom.Write16(startAddress, pointer);
                    // Modify
                    startAddress += 2;
                    // Leave for now
                    //if (startAddress == endAddress)
                    //    break;
                    pointer += cam.GetBytes().Length;

                }
                while (startAddress < endAddress - 2)
                {
                    startAddress += 2;
                    rom.Write16(startAddress, pointer);
                }



                //return;
                foreach (var v in verticalCameras)
                {
                    v.WriteCamToROM();
                }
            }
            else
            {
                MessageBox.Show("Too many cameras.\nCameras not updated in ROM");
            }
        }

        public int SizeOfVerticalCameras()
        {
            int offset;
            if (levelCode == 0x6d)
            {
                offset = 0xb35f;
            }
            else
            {
                offset = 0xab8c;
            }

            int start = 0xb80000 + offset + rom.verticalCameraStart[levelCode];
            int end = 0xb80000 + offset + rom.verticalCameraEnd[levelCode];
            int dif = (end - start + 2) / 2;
            if (dif < verticalCameras.Count)
            {
                return verticalCameras.Count * 0x10000;
            }

            int endAddressOG = rom.Read16(end + 2);
            if (levelCode == 0x6d)
            {
                endAddressOG = 0xb423;
            }
            int startAddressOG = rom.Read16(start);
            int romSize = endAddressOG - startAddressOG;
            int potentialSize = 0;
            foreach (var vCam in verticalCameras)
            {
                int z = verticalCameras.IndexOf(vCam);
                potentialSize += vCam.GetBytes().Length;
            }
            return (potentialSize);
        }
        private bool CheckSizeOfVerticalCameras()
        {
            int size = SizeOfVerticalCameras();
            int offset;
            if (levelCode == 0x6d)
            {
                offset = 0xb35f;
            }
            else
            {
                offset = 0xab8c;
            }

            int start = 0xb80000 + offset + rom.verticalCameraStart[levelCode];
            int end = 0xb80000 + offset + rom.verticalCameraEnd[levelCode];
            ushort endAddressOG = rom.Read16(end + 2);
            if (levelCode == 0x6d)
            {
                endAddressOG = 0xb423;
            }
            ushort startAddressOG = rom.Read16(start);
            int romSize = endAddressOG - startAddressOG;

            return size <= romSize;

        }
        private void AutoconnectVerticalCameras()
        {
            Dictionary<string, string> oppositeDirectionLUT = new Dictionary<string, string>()
            {
                ["U"] = "D",
                ["D"] = "U",
                ["L"] = "R",
                ["R"] = "L",
            };
            for (int i = 0; i < verticalCameras.Count - 1; i++)
            {
                // Look at camera i
                var camera = verticalCameras[i];
                // Look at next camera
                var nextCamera = verticalCameras[i + 1];
                string direction = nextCamera.FindDirectionOfNextCamera(camera.xStart, camera.yStart, camera.xEnd, camera.yEnd);
                camera.AddUniqueConnection(direction, 1, true);

            }
        }
        private void ConnectNextVerticalCamera (int index)
        {
            Dictionary<string, string> oppositeDirectionLUT = new Dictionary<string, string>()
            {
                ["U"] = "D",
                ["D"] = "U",
                ["L"] = "R",
                ["R"] = "L",
            };
            // Look at camera i
            var camera = verticalCameras[index];
            // Look at next camera
            var nextCamera = verticalCameras[index + 1];
            string direction = nextCamera.FindDirectionOfNextCamera(camera.xStart, camera.yStart, camera.xEnd, camera.yEnd);
            camera.AddUniqueConnection(direction, 1, true);

        }
        public void ConnectAllVerticalCameras()
        {
            AutoconnectVerticalCameras();

            Dictionary<string, string> oppositeDirectionLUT = new Dictionary<string, string>()
            {
                ["U"] = "D",
                ["D"] = "U",
                ["L"] = "R",
                ["R"] = "L",
            };
            // Look at each camera
            for (int i = 0; i < verticalCameras.Count; i++)
            {
                var verticalCamera = verticalCameras[i];
                // Search connections
                for (int j = 0; j < verticalCamera.vConnections.Count; j++)
                {
                    var connection = verticalCamera.vConnections[j];
                    // What direction is this in? 
                    string directionFrom = connection.direction;
                    // Where do we go?
                    string directionTo = oppositeDirectionLUT[directionFrom];
                    // Is this a relative pointer or absolute?
                    var relative = connection.relative;
                    var connectFrom = i;
                    var connectTo = connection.nextIndex;
                    int connectToAdd = connection.nextIndex;
                    if (relative)
                    {
                        if (connectTo >= 8)
                        {
                            connectTo -= 0x10;
                            connectToAdd = 0x10 - connectToAdd;
                        }
                        else
                        {
                            connectToAdd = 0x10 - connectToAdd;
                        }
                        connectTo += connectFrom;
                    }
                    // Connect if that camera exists
                    if (connectTo < verticalCameras.Count && connectTo >= 0)
                    {
                        verticalCameras[connectTo].AddUniqueConnection(directionTo, connectToAdd, relative);
                    }
                }
            }
            foreach (var camera in verticalCameras)
            {
                camera.SetAllMultiples();
            }

        }
        public void ConnectVerticalCameras(int index)
        {
            ConnectNextVerticalCamera(index);

            Dictionary<string, string> oppositeDirectionLUT = new Dictionary<string, string>()
            {
                ["U"] = "D",
                ["D"] = "U",
                ["L"] = "R",
                ["R"] = "L",
            };
            // Look at each camera
            for (int i = index; i <= index; i++)
            {
                var verticalCamera = verticalCameras[i];
                // Search connections
                for (int j = 0; j < verticalCamera.vConnections.Count; j++)
                {
                    var connection = verticalCamera.vConnections[j];
                    // What direction is this in? 
                    string directionFrom = connection.direction;
                    // Where do we go?
                    string directionTo = oppositeDirectionLUT[directionFrom];
                    // Is this a relative pointer or absolute?
                    var relative = connection.relative;
                    var connectFrom = i;
                    var connectTo = connection.nextIndex;
                    int connectToAdd = connection.nextIndex;
                    if (relative)
                    {
                        if (connectTo >= 8)
                        {
                            connectTo -= 0x10;
                            connectToAdd = 0x10 - connectToAdd;
                        }
                        else
                        {
                            connectToAdd = 0x10 - connectToAdd;
                        }
                        connectTo += connectFrom;
                    }
                    // Connect if that camera exists
                    if (connectTo < verticalCameras.Count && connectTo >= 0)
                    {
                        verticalCameras[connectTo].AddUniqueConnection(directionTo, connectToAdd, relative);
                    }
                }
            }
            verticalCameras[index].SetAllMultiples();
        }
    }
}
