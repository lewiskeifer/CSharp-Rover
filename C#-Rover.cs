using System;
using System.Collections.Generic;

public class Program {
    public static int MAX_Y = 4;
    public static int MAX_X = 4;

    enum Lateral {
        LEFT,
        RIGHT
    };

    enum Direction {
        NORTH,
        EAST,
        SOUTH,
        WEST
    };

    struct Coordinate {
        public int x { get; set; }
        public int y { get; set; }
    }

    class Rover {
        private Coordinate coordinate;
        private Direction direction;
        private char[,] grid;

        public Rover(Coordinate coordinate_in, Direction direction_in) {
            this.coordinate = coordinate_in;
            this.direction = direction_in;
            this.grid = new char[MAX_X, MAX_Y];
            // Initialize grid with empty spaces
            for (int x = 0; x < MAX_X; x++) {
                for (int y = 0; y < MAX_Y; y++) {
                    this.grid[x, y] = '.';
                }
            }
            // Mark starting position
            this.grid[coordinate_in.x, coordinate_in.y] = GetDirectionChar(direction_in);
        }

        private char GetDirectionChar(Direction dir) {
            switch (dir) {
                case Direction.NORTH: return '^';
                case Direction.EAST: return '>';
                case Direction.SOUTH: return 'v';
                case Direction.WEST: return '<';
                default: return '*';
            }
        }

        public void Rotate(Lateral lateral) {
            int newDirection = (int)(this.direction);
            if (lateral == Lateral.LEFT) {
                newDirection--;
            }
            else if (lateral == Lateral.RIGHT) {
                newDirection++;
            }
            this.direction = (Direction)(((newDirection % 4) + 4) % 4);
            // Update grid to show new direction at current position
            this.grid[this.coordinate.x, this.coordinate.y] = GetDirectionChar(this.direction);
        }

        public void Move(int distance) {
            int oldX = this.coordinate.x;
            int oldY = this.coordinate.y;
            int newY = this.coordinate.y;
            int newX = this.coordinate.x;
            
            // Mark old position as visited (use * if not already marked with direction)
            if (this.grid[oldX, oldY] == GetDirectionChar(this.direction)) {
                this.grid[oldX, oldY] = '*';
            }
            
            switch (this.direction) {
                case Direction.NORTH:
                    newY += distance;
                    if (newY >= MAX_Y) {
                        return;
                    }
                    this.coordinate.y = newY;
                    break;
                case Direction.EAST:
                    newX += distance;
                    if (newX >= MAX_X) {
                        return;
                    }
                    this.coordinate.x = newX;
                    break;
                case Direction.SOUTH:
                    newY -= distance;
                    if (newY < 0) {
                        return;
                    }
                    this.coordinate.y = newY;
                    break;
                case Direction.WEST:
                    newX -= distance;
                    if (newX < 0) {
                        return;
                    }
                    this.coordinate.x = newX;
                    break;
            }
            // Mark new position with current direction
            this.grid[this.coordinate.x, this.coordinate.y] = GetDirectionChar(this.direction);
        }

        public void Print() {
            // Print grid from top to bottom (y decreases from top)
            for (int y = MAX_Y - 1; y >= 0; y--) {
                Console.Write($"{y} ");
                for (int x = 0; x < MAX_X; x++) {
                    Console.Write(this.grid[x, y] + " ");
                }
                Console.WriteLine();
            }
            // Print x-axis labels
            Console.Write("  ");
            for (int x = 0; x < MAX_X; x++) {
                Console.Write($"{x} ");
            }
            Console.WriteLine();
            Console.WriteLine($"Current position: ({this.coordinate.x}, {this.coordinate.y}) facing {this.direction}");
        }

    };

    public static void Main(string[] args) {
        Coordinate coordinate = new Coordinate();
        Rover rover = new Rover(coordinate, Direction.NORTH);

        string cmd = string.Empty;

        while (cmd != "q") {
            Console.WriteLine("Enter input:");
            cmd = Console.ReadLine();
            char command = cmd[0];

            switch (command) {
                case 'm':
                    rover.Move(1);
                    break;
                case 'r':
                    rover.Rotate(Lateral.RIGHT);
                    break;
                case 'p':
                    rover.Print();
                    break;
            }
        }
    }
}
