using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data.SqlClient;
using DataManagement.Models;
using System.Data;


namespace DataManagement
{
    public class DataAccess
    {
        #region TeamMethods
        /// <summary>
        /// Retrieves all the team records from the database
        /// </summary>
        /// <returns>A list of team objects representing the rows of the database table</returns>
        public List<Team> GetAllTeams()
        {
            //Using statement to manage the connection to the databse and close it
            //once completed.
            using (var connection = ConnectionBuilder.GetConnection())
            {
                //The query to be performed
                string query = "SELECT * FROM Teams";
                return connection.Query<Team>(query).ToList();
            }
        }

        public void SaveTeam(Team newTeam)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "INSERT INTO Teams (TeamName, PrimaryContact, ContactPhone, ContactEmail, Points)" +
                               "VALUES (@TeamName, @PrimaryContact, @ContactPhone, @ContactEmail, @Points)";
                connection.Execute(query, newTeam);
            }
        }

        public void UpdateTeam(Team teamDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "UPDATE Teams " +
                               "SET TeamName = @TeamName, PrimaryContact = @PrimaryContact, " +
                               "ContactPhone = @ContactPhone, ContactEmail = @ContactEmail, Points = @Points " +
                               "WHERE Id = @Id ";

                connection.Execute(query, teamDetails);
            }
        }

        public void DeleteTeam(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "DELETE FROM Teams " +
                              $"WHERE Id = {id}";

                connection.Execute(query);
            }
        }

        public Team GetTeamById(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM Teams " +
                               $"WHERE Id = {id}";

                return connection.QuerySingle<Team>(query);
            }
        }
        #endregion

        #region EventMethods

        public List<Event> GetAllEvents()
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM Events";
                return connection.Query<Event>(query).ToList();
            }
        }

        public void SaveEvent(Event newEvent)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "INSERT INTO Events (EventName, EventLocation, EventDate) " +
                               "VALUES (@EventName, @EventLocation, @EventDate)";
                connection.Execute(query, newEvent);
            }
        }

        public void UpdateEvent(Event eventDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "UPDATE Events " +
                               "SET EventName = @EventName, EventLocation = @EventLocation, EventDate = @EventDate " +
                               "WHERE Id = @Id ";

                connection.Execute(query, eventDetails);
            }
        }

        public void DeleteEvent(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "DELETE FROM Events " +
                              $"WHERE Id = {id}";

                connection.Execute(query);
            }
        }
        public Event GetEventById(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM Events " +
                               $"WHERE Id = {id}";

                return connection.QuerySingle<Event>(query);
            }
        }
        #endregion

        #region GameTypeMethods
        public List<GameType> GetAllGameTypes()
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM GameTypes";
                return connection.Query<GameType>(query).ToList();
            }
        }

        public void SaveGameType(GameType gameTypeDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                //Build the query string to tell SQL to add a new type
                string query = "INSERT INTO GameTypes (GameTypeName) " +
                               "VALUES (@GameTypeName)";
                //Execute the query to add the new record.
                connection.Execute(query, gameTypeDetails);
            }
        }

        #endregion

        #region GameMethods

        public List<GameView> GetAllGames()
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT Games.Id, Games.GameName, " +
                                "GameTypes.GameTypeName AS GameType " +
                                "FROM Games " +
                                "INNER JOIN GameTypes ON Games.GameTypeId = GameTypes.Id";

                return connection.Query<GameView>(query).ToList();
            }
        }

        public void SaveGame(Game gameDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "INSERT INTO Games (GameName, GameTypeId) " +
                               "VALUES (@GameName, @GameTypeId)";

                connection.Execute(query, gameDetails);
            }
        }

        public void UpdateGame(Game gameDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "UPDATE Games " +
                               "SET GameName = @GameName, GameTypeId = @GameTypeId " +
                               "WHERE Id = @Id ";

                connection.Execute(query, gameDetails);
            }
        }
        public void DeleteGame(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "DELETE FROM Games " +
                              $"WHERE Id = {id}";

                connection.Execute(query);
            }
        }

        public Game GetGameById(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM Games " +
                               $"WHERE Id = {id}";

                return connection.QuerySingle<Game>(query);
            }
        }

        #endregion

        #region ResultTypeMethods
        public List<ResultType> GetAllResultTypes()
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM ResultTypes";
                return connection.Query<ResultType>(query).ToList();
            }
        }
        public void SaveResultType(ResultType resultTypeDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                //Build the query string to tell SQL to add a new type
                string query = "INSERT INTO ResultTypes (ResultTypeName) " +
                               "VALUES (@ResultTypeName)";
                //Execute the query to add the new record.
                connection.Execute(query, resultTypeDetails);
            }
        }
        #endregion

        #region ResultMethods

        public List<ResultView> GetAllResults()
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT Results.Id, " +
                               "teamJoin.TeamName AS Team, " +
                               "oppJoin.TeamName AS Opposition, " +
                               "Events.EventName AS Event, " +
                               "Games.GameName AS Game, " +
                               "ResultTypes.ResultTypeName AS GameResult " +
                               "FROM Results " +
                               "INNER JOIN Games ON Results.GameId = Games.Id " +
                               "INNER JOIN Events ON Results.EventId = Events.Id " +
                               "INNER JOIN ResultTypes ON Results.GameResultId = ResultTypes.Id " +
                               "INNER JOIN Teams as teamJoin ON Results.TeamId = teamJoin.Id " +
                               "INNER JOIN Teams as oppJoin ON Results.OppositionId = oppJoin.Id";

                return connection.Query<ResultView>(query).ToList();
            }
        }

        public void SaveResult(Result resultDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "INSERT INTO Results (TeamId, OppositionId, GameId, EventId, GameResultId) " +
                               "VALUES (@TeamId, @OppositionId, @GameId, @EventId, @GameResultId)";
                connection.Execute(query, resultDetails);
            }
        }
        public void UpdateResult(Result resultDetails)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "UPDATE Results " +
                               "SET TeamId = @TeamId, OppositionId = @OppositionId, GameId = @GameId, " +
                               "EventId = @EventId, GameResultId = @GameResultId " +
                               "WHERE Id = @Id ";

                connection.Execute(query, resultDetails);
            }
        }
        public Result GetResultById(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "SELECT * FROM Results " +
                               $"WHERE Id = {id}";

                return connection.QuerySingle<Result>(query);
            }
        }
        public void DeleteResult(int id)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "DELETE FROM Results " +
                              $"WHERE Id = {id}";

                connection.Execute(query);
            }
        }



        #endregion

        #region TeamResultsMethods
        private void AddPoints(SqlConnection connection, SqlTransaction transaction, int id, int pointsToAdd)
        {
            try
            {
                string query = "Update Teams " +
                               "SET Points = Points + @PointsToAdd " +
                               $"Where Id = {id}";
                var parameters = new { PointsToAdd = pointsToAdd, Id = id };
                connection.Execute(query, parameters, transaction);
            }
            catch (Exception x)
            {
                throw;
            }
        }

        public void UpdateTeam(Team teamDetails, int points)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                string query = "UPDATE Teams " +
                               "SET Points = @Points " +
                               "WHERE Id = @Id ";

                connection.Execute(query, teamDetails);
            }
        }

        public void PerformTeamTransaction(Team team, int pointsToAdd)
        {
            using (var connection = ConnectionBuilder.GetConnection())
            {
                //Check if our connection to the database opened automatically
                if (connection.State == ConnectionState.Closed)
                {
                    //If it didn't we will open it manually.
                    connection.Open();
                }
                //Create a transaction object using the connection
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // SaveResult(connection, transaction, result);
                        AddPoints(connection, transaction, team.Id, pointsToAdd);

                        transaction.Commit();
                    }
                    catch (Exception x)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        #endregion
    }
}
