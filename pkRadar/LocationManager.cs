using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MegaRadar
{
    public class DungeonInfo
    {
        public string HexId { get; set; }
        public string Name { get; set; }
        public string PortalCoordinates { get; set; }  // Where the portal to this dungeon is located
    }

    public class LocationInfo
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Type { get; set; }  // Town, Portal, RecallIsland, or Other
    }

    public class LocationManager
    {
        private static Dictionary<string, DungeonInfo> dungeons;  // Landblock -> Dungeon mapping
        private static List<LocationInfo> towns;
        private static List<LocationInfo> portals;
        private static List<LocationInfo> recallIslands;
        private static List<LocationInfo> locations;  // Fallback locationsdb
        private static bool isInitialized = false;

        public static void Initialize()
        {
            if (isInitialized) return;

            try
            {
                string assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string dataPath = Path.Combine(assemblyPath, "Data");

                // If Data folder doesn't exist in assembly location, try relative to documents
                if (!Directory.Exists(dataPath))
                {
                    string projectBase = Path.GetDirectoryName(Path.GetDirectoryName(assemblyPath));
                    dataPath = Path.Combine(projectBase, "pkRadar", "Data");
                }

                // Load all data files
                dungeons = LoadDungeons(Path.Combine(dataPath, "dungeons_new.txt"));
                towns = LoadSimpleLocations(Path.Combine(dataPath, "towns.txt"), "Town");
                portals = LoadSimpleLocations(Path.Combine(dataPath, "portals.txt"), "Portal");
                recallIslands = LoadSimpleLocations(Path.Combine(dataPath, "recall_locations.txt"), "RecallIsland");
                locations = LoadFallbackLocations(Path.Combine(dataPath, "locationsdb.txt"));

                isInitialized = true;
            }
            catch (Exception)
            {
                // Silent fail - initialize empty collections
                dungeons = new Dictionary<string, DungeonInfo>();
                towns = new List<LocationInfo>();
                portals = new List<LocationInfo>();
                recallIslands = new List<LocationInfo>();
                locations = new List<LocationInfo>();
                isInitialized = true;
            }
        }

        private static Dictionary<string, DungeonInfo> LoadDungeons(string filePath)
        {
            var result = new Dictionary<string, DungeonInfo>();
            if (!File.Exists(filePath)) return result;

            bool firstLine = true;
            foreach (var line in File.ReadAllLines(filePath))
            {
                if (firstLine) { firstLine = false; continue; }  // Skip header
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(';');
                if (parts.Length < 2) continue;

                var hexId = parts[0].Trim().ToUpper();
                var name = parts[1].Trim();
                var portalCoords = parts.Length > 2 ? parts[2].Trim() : "";

                if (!string.IsNullOrEmpty(hexId) && !string.IsNullOrEmpty(name))
                {
                    result[hexId] = new DungeonInfo
                    {
                        HexId = hexId,
                        Name = name,
                        PortalCoordinates = portalCoords
                    };
                }
            }

            return result;
        }

        private static List<LocationInfo> LoadSimpleLocations(string filePath, string type)
        {
            var result = new List<LocationInfo>();
            if (!File.Exists(filePath)) return result;

            bool firstLine = true;
            foreach (var line in File.ReadAllLines(filePath))
            {
                if (firstLine) { firstLine = false; continue; }  // Skip header
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(';');
                if (parts.Length < 2) continue;

                var name = parts[0].Trim();
                var coords = parts[1].Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(coords)) continue;

                // Parse coordinates like "33.8s, 85.3w" or "42.3N, 33.3E"
                var location = ParseCoordinates(name, coords, type);
                if (location != null)
                {
                    result.Add(location);
                }
            }

            return result;
        }

        private static LocationInfo ParseCoordinates(string name, string coordStr, string type)
        {
            try
            {
                // Remove quotes if present
                coordStr = coordStr.Trim('"').Trim();

                // Split by comma
                var parts = coordStr.Split(',');
                if (parts.Length != 2) return null;

                // Parse latitude
                string latStr = parts[0].Trim().ToUpper();
                char latDir = latStr[latStr.Length - 1];
                if (latDir != 'N' && latDir != 'S') return null;
                double latValue = double.Parse(latStr.Substring(0, latStr.Length - 1));
                double lat = latDir == 'S' ? -latValue : latValue;

                // Parse longitude
                string lonStr = parts[1].Trim().ToUpper();
                char lonDir = lonStr[lonStr.Length - 1];
                if (lonDir != 'E' && lonDir != 'W') return null;
                double lonValue = double.Parse(lonStr.Substring(0, lonStr.Length - 1));
                double lon = lonDir == 'W' ? -lonValue : lonValue;

                return new LocationInfo
                {
                    Name = name,
                    Latitude = lat,
                    Longitude = lon,
                    Type = type
                };
            }
            catch
            {
                return null;
            }
        }

        private static List<LocationInfo> LoadFallbackLocations(string filePath)
        {
            var result = new List<LocationInfo>();
            if (!File.Exists(filePath)) return result;

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (!line.StartsWith("id;")) continue;

                var parts = line.Split(';');
                if (parts.Length < 20) continue;

                try
                {
                    double lat, lon;
                    if (!double.TryParse(parts[4], out lat)) continue;
                    if (!double.TryParse(parts[5], out lon)) continue;

                    // AC database uses inverted latitude convention
                    lat = -lat;

                    result.Add(new LocationInfo
                    {
                        Name = parts[7],
                        Latitude = lat,
                        Longitude = lon,
                        Type = parts[8]
                    });
                }
                catch
                {
                    continue;
                }
            }

            return result;
        }

        /// <summary>
        /// Simple distance calculation (Euclidean)
        /// </summary>
        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double dLat = lat2 - lat1;
            double dLon = lon2 - lon1;
            return Math.Sqrt(dLat * dLat + dLon * dLon);
        }

        /// <summary>
        /// Extract landblock ID from full landblock value
        /// Full value like 0x00AF0118 -> returns 0x00AF (175 decimal)
        /// </summary>
        private static int ExtractLandblockId(int fullLandblock)
        {
            // Convert to hex string (8 chars), take first 4 chars, convert back to int
            string hex = fullLandblock.ToString("X8");
            string landblockHex = hex.Substring(0, 4);
            return int.Parse(landblockHex, NumberStyles.HexNumber);
        }

        /// <summary>
        /// Find dungeon by landblock (convert landblock int to hex)
        /// </summary>
        public static DungeonInfo FindDungeonByLandblock(int landblock)
        {
            if (!isInitialized) Initialize();
            if (dungeons == null) return null;

            // Extract just the landblock ID (upper 16 bits)
            int landblockId = ExtractLandblockId(landblock);

            string hexId = landblockId.ToString("X4");
            if (dungeons.TryGetValue(hexId, out var dungeon))
            {
                return dungeon;
            }
            return null;
        }

        /// <summary>
        /// Find closest location with new priority system:
        /// 1. Recall Islands within 5.0 clicks
        /// 2. Towns within 2.0 clicks
        /// 3. Closest Portal
        /// 4. Fallback to locationsdb.txt
        /// </summary>
        private static LocationInfo FindNearestLocation(double lat, double lon)
        {
            if (!isInitialized) Initialize();

            const double recallIslandThreshold = 5.0;
            const double townThreshold = 2.0;
            const double maxSearchThreshold = 20.0;

            // PRIORITY 1: Recall Islands within 5.0 clicks
            LocationInfo nearestRecallIsland = null;
            double minRecallIslandDist = double.MaxValue;

            foreach (var island in recallIslands)
            {
                double distance = CalculateDistance(lat, lon, island.Latitude, island.Longitude);
                if (distance <= recallIslandThreshold && distance < minRecallIslandDist)
                {
                    minRecallIslandDist = distance;
                    nearestRecallIsland = island;
                }
            }

            if (nearestRecallIsland != null) return nearestRecallIsland;

            // PRIORITY 2: Towns within 2.0 clicks
            LocationInfo nearestTown = null;
            double minTownDist = double.MaxValue;

            foreach (var town in towns)
            {
                double distance = CalculateDistance(lat, lon, town.Latitude, town.Longitude);
                if (distance <= townThreshold && distance < minTownDist)
                {
                    minTownDist = distance;
                    nearestTown = town;
                }
            }

            if (nearestTown != null) return nearestTown;

            // PRIORITY 3: Closest Portal (within search threshold)
            LocationInfo nearestPortal = null;
            double minPortalDist = double.MaxValue;

            foreach (var portal in portals)
            {
                double distance = CalculateDistance(lat, lon, portal.Latitude, portal.Longitude);
                if (distance <= maxSearchThreshold && distance < minPortalDist)
                {
                    minPortalDist = distance;
                    nearestPortal = portal;
                }
            }

            if (nearestPortal != null) return nearestPortal;

            // PRIORITY 4: Fallback to locationsdb.txt - return closest of any type
            LocationInfo nearestFallback = null;
            double minFallbackDist = double.MaxValue;

            foreach (var location in locations)
            {
                double distance = CalculateDistance(lat, lon, location.Latitude, location.Longitude);
                if (distance <= maxSearchThreshold && distance < minFallbackDist)
                {
                    minFallbackDist = distance;
                    nearestFallback = location;
                }
            }

            return nearestFallback;
        }

        /// <summary>
        /// Get formatted location string with landblock-based lookup (preferred for dungeons) and coordinates
        /// Example: "War Room" or "12.1N, 92.7W (near Holtburg)"
        /// </summary>
        public static string FormatCoordinatesWithLocation(double lat, double lon, int landblock = 0)
        {
            string nsDir = lat >= 0 ? "N" : "S";
            string ewDir = lon >= 0 ? "E" : "W";
            string coordStr = $"{Math.Abs(lat):N1}{nsDir}, {Math.Abs(lon):N1}{ewDir}";

            // PRIORITY 1: Try landblock-based dungeon lookup if landblock provided
            if (landblock != 0)
            {
                var dungeon = FindDungeonByLandblock(landblock);
                if (dungeon != null)
                {
                    // For dungeons, just return the name (coordinates are meaningless underground)
                    return dungeon.Name;
                }
            }

            // PRIORITY 2-5: Try coordinate-based lookup with new priority system
            var location = FindNearestLocation(lat, lon);
            if (location != null)
            {
                return $"{coordStr} (near {location.Name})";
            }

            return coordStr;
        }
    }
}
