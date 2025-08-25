using Dapper;
using DataManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataManagement
{
    public class DatabaseBuilder : DataAccess
    {
        /// <summary>
        /// Queries the databse to see if the database named in the connecitn string currentyl exists in the SQL server instance.
        /// </summary>
        /// <returns>A boolean to confirm whether the database exists or not</returns>
        public bool CheckDatabaseExists()
        {
            //Our connection object to link to the database
            SqlConnection connection = ConnectionBuilder.GetConnection();
            //Custom connection string to only connect to the server layer of your SQL Database
            string connectionString = $"Data Source={connection.DataSource}; Integrated Security = True";
            //Our Query to be executed
            string query = $"SELECT * FROM sys.databases where Name='{connection.Database}'";
            //Variable to track result of method.
            bool isExist = false;
            //Create using statment to manage conneciotn and close once completed.
            using (connection = new SqlConnection(connectionString))
            {
                //Open a connection to the server
                connection.Open();
                //A command object which will send our request to the Database <= Normally done for us by Dapper 
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    //Create a reader to read the results of ther SQL response
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        //Get the reader to check if the database found the database, if so therer will be 1 row. 
                        isExist = reader.HasRows;
                    }
                }
                //Close the server connection
                connection.Close();
            }
            //Retrun the true/false status of the isExists variable.
            return isExist;
        }

        public void CreateDatabase()
        {
            //Our connection object to link to the database
            SqlConnection connection = ConnectionBuilder.GetConnection();
            try
            {
                //Custom connection string to only connect to the server layer of your SQL Database
                string connectionString = $"Data Source={connection.DataSource}; Integrated Security = True";
                //Query to build new Database if it does not already exist.
                string query = $"CREATE DATABASE {connection.Database}";

                using (connection = new SqlConnection(connectionString))
                {
                    //A command object which will send our request to the Database <= Normally done for us by Dapper 
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        //Checks if the connection is currently open, if not, it opens the connection.<= Normally done for us by Dapper 
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }

                        //Executes an SQL Request that does not expect a response(Query) to be returned.
                        command.ExecuteNonQuery();
                        //Closes the connection to the database manually.<= Normally done for us by Dapper 
                        connection.Close();
                    }
                }
            }
            catch (Exception e)
            {

            }
        }

        private void CreateTable(string name, string structure)
        {
            try
            {
                //Partial query to build table in database. Parameters passe to method will be inserted to complete the query string.
                string query = $"CREATE TABLE {name} ({structure})";
                //Our using statemtnqwhich builds our connection and disposes of it once finished.
                using (var connection = ConnectionBuilder.GetConnection())
                {
                    //Passes the query to the databse to be perfomed.
                    connection.Execute(query);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка при создании таблицы: {e.Message}");
            }
        }

        public void GenerateDatabaseTablesAndData()
        {
            BuildTeamsTable();
            BuildEventsTable();
            BuildGameTypesTable();
            BuildGamesTable();
            BuildResultTypesTable();
            BuildResultsTable();

           // SeedTeamsTable();
           // SeedEventsTable();
           SeedGameTypesTable();
           // SeedGamesTable();
           SeedResultTypesTable();
           // SeedResultsTable();
        }

        #region BiuldTablesMethods
        private void BuildTeamsTable()
        {
            string tableName = "Teams";
            string structure = "Id int IDENTITY(1,1) PRIMARY KEY, " +
                               "TeamName VARCHAR(50) NOT NULL, " +
                               "PrimaryContact VARCHAR(50) NOT NULL, " +
                               "ContactPhone VARCHAR(20) NOT NULL, " +
                               "ContactEmail VARCHAR(50) NOT NULL, " +
                               "Points INT NOT NULL ";

            CreateTable(tableName, structure);
        }
        private void BuildEventsTable()
        {
            string tableName = "Events";
            string structure = "Id int IDENTITY(1,1) PRIMARY KEY, " +
                               "EventName VARCHAR(50) NOT NULL, " +
                               "EventLocation VARCHAR(50) NOT NULL, " +
                               "EventDate DATETIME NOT NULL ";

            CreateTable(tableName, structure);
        }
        private void BuildGameTypesTable()
        {
            string tableName = "GameTypes";
            string structure = "Id int IDENTITY(1,1) PRIMARY KEY, " +
                               "GameTypeName VARCHAR(10) NOT NULL ";

            CreateTable(tableName, structure);
        }
        private void BuildGamesTable()
        {
            string tableName = "Games";
            string structure = "Id int IDENTITY(1,1) PRIMARY KEY, " +
                               "GameName VARCHAR(50) NOT NULL, " +
                               "GameTypeId int NOT NULL " +
                               "FOREIGN KEY (GameTypeId) REFERENCES GameTypes(Id) ";

            CreateTable(tableName, structure);
        }
        private void BuildResultTypesTable()
        {
            string tableName = "ResultTypes";
            string structure = "Id int IDENTITY(1,1) PRIMARY KEY, " +
                               "ResultTypeName VARCHAR(10) NOT NULL ";

            CreateTable(tableName, structure);
        }
        private void BuildResultsTable()
        {
            string tableName = "Results";
            string structure = "Id int IDENTITY(1,1) PRIMARY KEY, " +
                               "TeamId int NOT NULL, " +
                               "OppositionId int NOT NULL, " +
                               "GameId int NOT NULL, " +
                               "EventId int NOT NULL, " +
                               "GameResultId int NOT NULL " +
                               "FOREIGN KEY (TeamId) REFERENCES Teams(Id), " +
                               "FOREIGN KEY (OppositionId) REFERENCES Teams(Id), " +
                               "FOREIGN KEY (GameId) REFERENCES Games(Id), " +
                               "FOREIGN KEY (EventId) REFERENCES Events(Id), " +
                               "FOREIGN KEY (GameResultId) REFERENCES ResultTypes(Id) ";

            CreateTable(tableName, structure);
        }
        #endregion


        #region SeedTablesMethods

        private void SeedGameTypesTable()
        {
            List<GameType> gameTypes = new List<GameType>
            {
                new GameType
                {
                    GameTypeName = "Team"
                },
                new GameType
                {
                    GameTypeName = "Solo"
                }
            };
            foreach (var gameType in gameTypes)
            {
                SaveGameType(gameType);
            }
        }

        private void SeedResultTypesTable()
        {
            List<ResultType> resultTypes = new List<ResultType>
            {
                new ResultType
                {
                    ResultTypeName = "WIN"
                },
                new ResultType
                {
                    ResultTypeName = "DRAW"
                },
                new ResultType
                {
                    ResultTypeName = "LOSE"
                }
            };
            foreach (var resultType in resultTypes)
            {
                SaveResultType(resultType);
            }
        }

        /*
        private void SeedTeamsTable()
        {
            List<Team> teams = new List<Team>
            {
              new Team
              {
                TeamName = "Tigers",
                PrimaryContact = "John",
                ContactPhone = "0485695632",
                ContactEmail = "John@gmail.com",
                Points = 52
              },
              new Team
              {
                TeamName = "Lions",
                PrimaryContact = "Karl",
                ContactPhone = "0484512025",
                ContactEmail = "Karl@gmail.com",
                Points = 50
              },
              new Team
              {
                TeamName = "Bears",
                PrimaryContact = "Mike",
                ContactPhone = "04745120369",
                ContactEmail = "Mike@gmail.com",
                Points = 45
              }
            };

            foreach (var team in teams)
            {
                SaveTeam(team);
            }
        }

        private void SeedEventsTable()
        {
            List<Event> events = new List<Event>
            {
                new Event
                {
                    EventName = "Realm_Wars_2023",
                    EventLocation = "Sydney Olympic Park, Sydney",
                    EventDate = DateTime.Now.AddDays(-450),
                },
                new Event
                {
                    EventName = "Race_Con_2024",
                    EventLocation = "Suncorp Stadium, Brisbane",
                    EventDate = DateTime.Now.AddDays(-30),
                },

                new Event
                {
                    EventName = "Starfront_Clash_2023",
                    EventLocation = "Adelaide Oval, Adelaide",
                    EventDate = DateTime.Now.AddDays(-520),
                }
            };
            foreach (var even in events)
            {
                SaveEvent(even);
            }
        }
       
        private void SeedGamesTable()
        {
            List<Game> games = new List<Game>
            {
                new Game
                {
                    GameName = "League Of Heroes",
                    GameTypeId = 2
                },
                new Game
                {
                    GameName = "Mighty Kart",
                    GameTypeId = 1
                }
            };
            foreach (var game in games)
            {
                SaveGame(game);
           }
        }

        private void SeedResultsTable()
        {
            List<Result> results = new List<Result>
            {
                new Result
                {
                    TeamId = 1,
                    OppositionId = 2,
                    GameId = 2,
                    EventId = 3,
                    GameResultId = 1
                },
                new Result
                {
                    TeamId = 3,
                    OppositionId = 1,
                    GameId = 1,
                    EventId = 1,
                    GameResultId = 2
                },
                new Result
                {
                    TeamId = 2,
                    OppositionId = 3,
                    GameId = 2,
                    EventId = 2,
                    GameResultId = 3
                }
            };
            foreach (var result in results)
            {
                SaveResult(result);
            }
        }
*/
        #endregion
    }
}
