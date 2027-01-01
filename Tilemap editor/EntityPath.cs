using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tilemap_editor
{
    class EntityPath
    {
        List<EntityPathPoints> pathPoints;
    }
    class EntityPathPoints
    {
        public int x = 0;
        public int y = 0;
        public int x_displacement = 0;
        public int y_displacement = 0;
        public int address = 0;
        public int relX = 0;
        public int relY = 0;
        public int ttlFromOrigin = 0;

        public EntityPathPoints(int x, int y, int address, int relX, int relY)
        {
            this.x = x;
            this.y = y;
            this.address = address;
            this.relX = relX;
            this.relY = relY;
        }
        public EntityPathPoints(int x, int y, int address)
        {
            this.x = x;
            this.y = y;
            this.address = address;
        }
        public EntityPathPoints(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public override string ToString()
        {
            return $"({x.ToString("X")}, {y.ToString("X")})";
        }

    }
}
