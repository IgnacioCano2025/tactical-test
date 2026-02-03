using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;

namespace TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions
{
    
    //TODO: This is not strictly a service. Unless we decide in the future that is going to be used in different sections of the game.

    public interface IEnergyCostProvider
    {
        public int GetCostOf(AthleteAction action);
        public bool IsEnergyEnoughNow(AthleteAction action);
    }

    public abstract class AthleteAction
    {
        public AthleteBehaviour athletePerforming;
        public LocalPlayer player; //TODO: Finish this implementation 
    }

    // TODO: In the end the commands will only be sent as a param like object. Then a actions handler or solver
    // Will be responsible for dealing with the actions results.

    class MoveAthlete : AthleteAction
    {
        public readonly TileBehaviour startingTile;
        public readonly TileBehaviour tileToMoveOn;
        public readonly int moveRange;
        
        public MoveAthlete()
        {
            player = null;
            athletePerforming = null;
            tileToMoveOn = null;
        }

        public MoveAthlete(LocalPlayer player, AthleteBehaviour athletePerforming, TileBehaviour tile, int moveRange)
        {
            this.player = player;
            this.athletePerforming = athletePerforming;
            this.moveRange = moveRange;
            tileToMoveOn = tile;
            startingTile = athletePerforming.CurrentTile;
        }
        
        public MoveAthlete(LocalPlayer player, AthleteBehaviour athletePerforming, TileBehaviour tile)
        {
            this.player = player;
            this.athletePerforming = athletePerforming;
            tileToMoveOn = tile;
            startingTile = athletePerforming.CurrentTile;
        }
    }
    
    class MoveAthleteWithBall : AthleteAction
    {
        public readonly TileBehaviour startingTile;
        public readonly TileBehaviour tileToMoveOn;
        public readonly int moveRange;

        public MoveAthleteWithBall()
        {
            player = null;
            athletePerforming = null;
            tileToMoveOn = null;
        }
        
        public MoveAthleteWithBall(LocalPlayer player ,AthleteBehaviour athletePerforming, TileBehaviour tileToMoveOn, int moveRange)
        {
            this.player = player;
            this.athletePerforming = athletePerforming;
            this.tileToMoveOn = tileToMoveOn;
            this.moveRange = moveRange;
            startingTile = athletePerforming.CurrentTile;
        }
        
        public MoveAthleteWithBall(LocalPlayer player ,AthleteBehaviour athletePerforming, TileBehaviour tileToMoveOn)
        {
            this.player = player;
            this.athletePerforming = athletePerforming;
            this.tileToMoveOn = tileToMoveOn;
            startingTile = athletePerforming.CurrentTile;
        }
    }

    class InitialPass : AthleteAction
    {
        public readonly AthleteBehaviour BallReceiver;

        public InitialPass()
        {
            player = null;
            athletePerforming = null;
            BallReceiver = null;
        }
        
        public InitialPass(LocalPlayer player, AthleteBehaviour sender, AthleteBehaviour ballReceiver)
        {
            this.player = player;
            athletePerforming = sender;
            BallReceiver = ballReceiver;
        }
    }
    
    class LowPass : AthleteAction
    {
        public readonly AthleteBehaviour BallReceiver;

        public LowPass()
        {
            player = null;
            athletePerforming = null;
            BallReceiver = null;
        }
        
        public LowPass(LocalPlayer player, AthleteBehaviour sender, AthleteBehaviour ballReceiver)
        {
            this.player = player;
            athletePerforming = sender;
            BallReceiver = ballReceiver;
        }
    }

    class LongPass : AthleteAction
    {
        public readonly AthleteBehaviour BallReceiver;

        public LongPass()
        {
            player = null;
            athletePerforming = null;
            BallReceiver = null;
        }
        
        public LongPass(LocalPlayer player, AthleteBehaviour sender, AthleteBehaviour ballReceiver)
        {
            this.player = player;
            athletePerforming = sender;
            BallReceiver = ballReceiver;
        }
    }
    
    class Shoot : AthleteAction
    {
        public Shoot()
        {
            player = null;
            athletePerforming = null;
        }
        
        public Shoot(LocalPlayer player, AthleteBehaviour shooter)
        {
            this.player = player;
            athletePerforming = shooter;
        }
    }
    
    class Tackle : AthleteAction
    {
        public readonly TileBehaviour tileToTackle;

        public Tackle()
        {
            player = null;
            athletePerforming = null;
            tileToTackle = null;
        }
        
        public Tackle(LocalPlayer player, AthleteBehaviour athlete, TileBehaviour tileToTackle)
        {
            this.player = player;
            athletePerforming = athlete;
            this.tileToTackle = tileToTackle;
        }
    }
    public class KeepPosition : AthleteAction
    {
        public KeepPosition()
        {
            player = null;
            athletePerforming = null;
        }
        
        public KeepPosition(LocalPlayer player, AthleteBehaviour athlete)
        {
            this.player = player;
            athletePerforming = athlete;
        }
    }
    
    //TODO: Implement this
    public class Mark : AthleteAction
    {
        public readonly AthleteBehaviour athleteToMark;
        
        public Mark()
        {
            player = null;
            athletePerforming = null;
        }
        
        public Mark(LocalPlayer player, AthleteBehaviour athlete, AthleteBehaviour athleteToMark)
        {
            this.player = player;
            athletePerforming = athlete;
            this.athleteToMark = athleteToMark;
        }
    }

    public class CrossPass : AthleteAction
    {
        public readonly AthleteBehaviour BallReceiver;

        public CrossPass()
        {
            player = null;
            athletePerforming = null;
            BallReceiver = null;
        }
        
        public CrossPass(LocalPlayer player, AthleteBehaviour athlete, AthleteBehaviour ballReceiver)
        {
            this.player = player;
            athletePerforming = athlete;
            BallReceiver = ballReceiver;
        }
    }

    public class Assist : AthleteAction
    {
        public readonly AthleteBehaviour BallReceiver;

        public Assist()
        {
            player = null;
            athletePerforming = null;
            BallReceiver = null;
        }
        
        public Assist(LocalPlayer player, AthleteBehaviour athlete, AthleteBehaviour ballReceiver)
        {
            this.player = player;
            athletePerforming = athlete;
            BallReceiver = ballReceiver;
        }
    }
    
    public class NullAthleteAction : AthleteAction
    {
        
    }
}