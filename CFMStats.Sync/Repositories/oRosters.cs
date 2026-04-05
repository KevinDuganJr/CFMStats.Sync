using System.Collections.Generic;
using System.Data.SqlClient;
using CFMStats.Sync.DataContracts;
using CFMStats.Sync.DataContracts.JSON;
using CFMStats.Sync.Helpers;

namespace CFMStats.Sync.Repositories
{
    public class oRosters : Dictionary<int, oPlayer>
    {

        public bool SetToFreeAgentAndRetired(int leagueId)
        {
            var sp = new StoredProc
            {
                Name = "SetPlayersAsRetiredAndFreeAgent",
                ParameterSet = new SqlCommand()
            };

            sp.ParameterSet.Parameters.AddWithValue("@leagueId", leagueId);

            return StoredProc.NonQuery(sp);
        }

        public void UpdateAbility(int leagueId, JSONRosters.Signatureslotlist ability)
        {
            var sp = new StoredProc
            {
                Name = "Abilities_update",
                ParameterSet = new SqlCommand()
            };

            sp.ParameterSet.Parameters.AddWithValue("@leagueId", leagueId);
            sp.ParameterSet.Parameters.AddWithValue("@signatureLogoId", ability.signatureAbility.signatureLogoId);
            sp.ParameterSet.Parameters.AddWithValue("@signatureTitle", ability.signatureAbility.signatureTitle);
            sp.ParameterSet.Parameters.AddWithValue("@signatureDescription", ability.signatureAbility.signatureDescription);
            sp.ParameterSet.Parameters.AddWithValue("@signatureActivationDescription", ability.signatureAbility.signatureActivationDescription);
            sp.ParameterSet.Parameters.AddWithValue("@signatureDeactivationDescription", ability.signatureAbility.signatureDeactivationDescription);

            var status = StoredProc.NonQuery(sp);
        }

        public bool UpdatePlayer(int leagueId, JSONRosters.Rosterinfolist i)
        {
            var sp = new StoredProc
            {
                Name = "Player_update",                
                ParameterSet = new SqlCommand()
            };

            sp.ParameterSet.Parameters.AddWithValue("@leagueId", leagueId);

            sp.ParameterSet.Parameters.AddWithValue("accelRating", i.accelRating);
            sp.ParameterSet.Parameters.AddWithValue("age", i.age);
            sp.ParameterSet.Parameters.AddWithValue("agilityRating", i.agilityRating);
            sp.ParameterSet.Parameters.AddWithValue("awareRating", i.awareRating);
            sp.ParameterSet.Parameters.AddWithValue("bCVRating", i.bCVRating);
            sp.ParameterSet.Parameters.AddWithValue("bigHitTrait", i.bigHitTrait);
            sp.ParameterSet.Parameters.AddWithValue("birthDay", i.birthDay);
            sp.ParameterSet.Parameters.AddWithValue("birthMonth", i.birthMonth);
            sp.ParameterSet.Parameters.AddWithValue("birthYear", i.birthYear);
            sp.ParameterSet.Parameters.AddWithValue("blockShedRating", i.blockShedRating);
            sp.ParameterSet.Parameters.AddWithValue("breakSackRating", i.breakSackRating);
            sp.ParameterSet.Parameters.AddWithValue("breakTackleRating", i.breakTackleRating);
            sp.ParameterSet.Parameters.AddWithValue("capHit", i.capHit);
            sp.ParameterSet.Parameters.AddWithValue("capReleaseNetSavings", i.capReleaseNetSavings);
            sp.ParameterSet.Parameters.AddWithValue("capReleasePenalty", i.capReleasePenalty);
            sp.ParameterSet.Parameters.AddWithValue("carryRating", i.carryRating);
            sp.ParameterSet.Parameters.AddWithValue("catchRating", i.catchRating);
            sp.ParameterSet.Parameters.AddWithValue("changeOfDirectionRating", i.changeOfDirectionRating);
            sp.ParameterSet.Parameters.AddWithValue("cITRating", i.cITRating);
            sp.ParameterSet.Parameters.AddWithValue("clutchTrait", i.clutchTrait);
            sp.ParameterSet.Parameters.AddWithValue("college", i.college);
            sp.ParameterSet.Parameters.AddWithValue("confRating", i.confRating);
            sp.ParameterSet.Parameters.AddWithValue("contractBonus", i.contractBonus);
            sp.ParameterSet.Parameters.AddWithValue("contractLength", i.contractLength);
            sp.ParameterSet.Parameters.AddWithValue("contractSalary", i.contractSalary);
            sp.ParameterSet.Parameters.AddWithValue("contractYearsLeft", i.contractYearsLeft);
            sp.ParameterSet.Parameters.AddWithValue("coverBallTrait", i.coverBallTrait);
            sp.ParameterSet.Parameters.AddWithValue("desiredBonus", i.desiredBonus);
            sp.ParameterSet.Parameters.AddWithValue("decisionMakerTrait", i.decisionMakerTrait);
            sp.ParameterSet.Parameters.AddWithValue("desiredLength", i.desiredLength);
            sp.ParameterSet.Parameters.AddWithValue("desiredSalary", i.desiredSalary);
            sp.ParameterSet.Parameters.AddWithValue("devTrait", i.devTrait);
            sp.ParameterSet.Parameters.AddWithValue("dLBullRushTrait", i.dLBullRushTrait);
            sp.ParameterSet.Parameters.AddWithValue("dLSpinTrait", i.dLSpinTrait);
            sp.ParameterSet.Parameters.AddWithValue("dLSwimTrait", i.dLSwimTrait);
            sp.ParameterSet.Parameters.AddWithValue("draftPick", i.draftPick);
            sp.ParameterSet.Parameters.AddWithValue("draftRound", i.draftRound);
            sp.ParameterSet.Parameters.AddWithValue("dropOpenPassTrait", i.dropOpenPassTrait);
            sp.ParameterSet.Parameters.AddWithValue("durabilityGrade", i.durabilityGrade);
            sp.ParameterSet.Parameters.AddWithValue("experiencePoints", i.experiencePoints);
            sp.ParameterSet.Parameters.AddWithValue("feetInBoundsTrait", i.feetInBoundsTrait);
            sp.ParameterSet.Parameters.AddWithValue("fightForYardsTrait", i.fightForYardsTrait);
            sp.ParameterSet.Parameters.AddWithValue("finesseMovesRating", i.finesseMovesRating);
            sp.ParameterSet.Parameters.AddWithValue("firstName", i.firstName);
            sp.ParameterSet.Parameters.AddWithValue("height", i.height);
            sp.ParameterSet.Parameters.AddWithValue("highMotorTrait", i.highMotorTrait);
            sp.ParameterSet.Parameters.AddWithValue("hitPowerRating", i.hitPowerRating);
            sp.ParameterSet.Parameters.AddWithValue("hPCatchTrait", i.hPCatchTrait);
            sp.ParameterSet.Parameters.AddWithValue("impactBlockRating", i.impactBlockRating);
            sp.ParameterSet.Parameters.AddWithValue("injuryLength", i.injuryLength);
            sp.ParameterSet.Parameters.AddWithValue("injuryRating", i.injuryRating);
            sp.ParameterSet.Parameters.AddWithValue("injuryType", i.injuryType);
            sp.ParameterSet.Parameters.AddWithValue("intangibleGrade", i.intangibleGrade);
            sp.ParameterSet.Parameters.AddWithValue("isActive", i.isActive);
            sp.ParameterSet.Parameters.AddWithValue("isFreeAgent", i.isFreeAgent);
            sp.ParameterSet.Parameters.AddWithValue("isOnIR", i.isOnIR);
            sp.ParameterSet.Parameters.AddWithValue("isOnPracticeSquad", i.isOnPracticeSquad);
            sp.ParameterSet.Parameters.AddWithValue("jerseyNum", i.jerseyNum);
            sp.ParameterSet.Parameters.AddWithValue("jukeMoveRating", i.jukeMoveRating);
            sp.ParameterSet.Parameters.AddWithValue("jumpRating", i.jumpRating);
            sp.ParameterSet.Parameters.AddWithValue("kickAccRating", i.kickAccRating);
            sp.ParameterSet.Parameters.AddWithValue("kickPowerRating", i.kickPowerRating);
            sp.ParameterSet.Parameters.AddWithValue("kickRetRating", i.kickRetRating);
            sp.ParameterSet.Parameters.AddWithValue("lastName", i.lastName);
            sp.ParameterSet.Parameters.AddWithValue("lBStyleTrait", i.lBStyleTrait);
            sp.ParameterSet.Parameters.AddWithValue("leadBlockRating", i.leadBlockRating);
            sp.ParameterSet.Parameters.AddWithValue("legacyScore", i.legacyScore);
            sp.ParameterSet.Parameters.AddWithValue("longSnapRating", i.longSnapRating); 
            sp.ParameterSet.Parameters.AddWithValue("manCoverRating", i.manCoverRating);
            sp.ParameterSet.Parameters.AddWithValue("passBlockFinesseRating", i.passBlockFinesseRating);
            sp.ParameterSet.Parameters.AddWithValue("passBlockPowerRating", i.passBlockPowerRating);
            sp.ParameterSet.Parameters.AddWithValue("passBlockRating", i.passBlockRating);
            sp.ParameterSet.Parameters.AddWithValue("penaltyTrait", i.penaltyTrait);
            sp.ParameterSet.Parameters.AddWithValue("physicalGrade", i.physicalGrade);
            sp.ParameterSet.Parameters.AddWithValue("playActionRating", i.playActionRating);
            sp.ParameterSet.Parameters.AddWithValue("playBallTrait", i.playBallTrait);
            sp.ParameterSet.Parameters.AddWithValue("playerBestOvr", i.playerBestOvr);
            sp.ParameterSet.Parameters.AddWithValue("playerSchemeOvr", i.playerSchemeOvr);
            sp.ParameterSet.Parameters.AddWithValue("playRecRating", i.playRecRating);
            sp.ParameterSet.Parameters.AddWithValue("portraitId", i.portraitId);
            sp.ParameterSet.Parameters.AddWithValue("posCatchTrait", i.posCatchTrait);
            sp.ParameterSet.Parameters.AddWithValue("position", i.position);
            sp.ParameterSet.Parameters.AddWithValue("powerMovesRating", i.powerMovesRating);
            sp.ParameterSet.Parameters.AddWithValue("predictTrait", i.predictTrait);
            sp.ParameterSet.Parameters.AddWithValue("presentationId", i.presentationId);
            sp.ParameterSet.Parameters.AddWithValue("pressRating", i.pressRating);
            sp.ParameterSet.Parameters.AddWithValue("productionGrade", i.productionGrade);
            sp.ParameterSet.Parameters.AddWithValue("pursuitRating", i.pursuitRating);
            sp.ParameterSet.Parameters.AddWithValue("qBStyleTrait", i.qBStyleTrait);
            sp.ParameterSet.Parameters.AddWithValue("releaseRating", i.releaseRating);
            sp.ParameterSet.Parameters.AddWithValue("reSignStatus", i.reSignStatus);
            sp.ParameterSet.Parameters.AddWithValue("rookieYear", i.rookieYear);
            sp.ParameterSet.Parameters.AddWithValue("rosterId", i.rosterId);
            sp.ParameterSet.Parameters.AddWithValue("routeRunDeepRating", i.routeRunDeepRating);
            sp.ParameterSet.Parameters.AddWithValue("routeRunMedRating", i.routeRunMedRating);
            sp.ParameterSet.Parameters.AddWithValue("routeRunShortRating", i.routeRunShortRating);
            sp.ParameterSet.Parameters.AddWithValue("runBlockFinesseRating", i.runBlockFinesseRating);
            sp.ParameterSet.Parameters.AddWithValue("runBlockPowerRating", i.runBlockPowerRating);
            sp.ParameterSet.Parameters.AddWithValue("runBlockRating", i.runBlockRating);
            sp.ParameterSet.Parameters.AddWithValue("runStyle", i.runStyle);
            sp.ParameterSet.Parameters.AddWithValue("scheme", i.scheme);
            sp.ParameterSet.Parameters.AddWithValue("sensePressureTrait", i.sensePressureTrait);
            sp.ParameterSet.Parameters.AddWithValue("sizeGrade", i.sizeGrade);
            sp.ParameterSet.Parameters.AddWithValue("skillPoints", i.skillPoints);
            sp.ParameterSet.Parameters.AddWithValue("specCatchRating", i.specCatchRating);
            sp.ParameterSet.Parameters.AddWithValue("speedRating", i.speedRating);
            sp.ParameterSet.Parameters.AddWithValue("spinMoveRating", i.spinMoveRating);
            sp.ParameterSet.Parameters.AddWithValue("staminaRating", i.staminaRating);
            sp.ParameterSet.Parameters.AddWithValue("stiffArmRating", i.stiffArmRating);
            sp.ParameterSet.Parameters.AddWithValue("strengthRating", i.strengthRating);
            sp.ParameterSet.Parameters.AddWithValue("stripBallTrait", i.stripBallTrait);
            sp.ParameterSet.Parameters.AddWithValue("tackleRating", i.tackleRating);
            sp.ParameterSet.Parameters.AddWithValue("teamId", i.teamId);
            sp.ParameterSet.Parameters.AddWithValue("teamSchemeOvr", i.teamSchemeOvr);
            sp.ParameterSet.Parameters.AddWithValue("throwAccDeepRating", i.throwAccDeepRating);
            sp.ParameterSet.Parameters.AddWithValue("throwAccMidRating", i.throwAccMidRating);
            sp.ParameterSet.Parameters.AddWithValue("throwAccRating", i.throwAccRating);
            sp.ParameterSet.Parameters.AddWithValue("throwAccShortRating", i.throwAccShortRating);
            sp.ParameterSet.Parameters.AddWithValue("throwAwayTrait", i.throwAwayTrait);
            sp.ParameterSet.Parameters.AddWithValue("throwOnRunRating", i.throwOnRunRating);
            sp.ParameterSet.Parameters.AddWithValue("throwPowerRating", i.throwPowerRating);
            sp.ParameterSet.Parameters.AddWithValue("throwUnderPressureRating", i.throwUnderPressureRating);
            sp.ParameterSet.Parameters.AddWithValue("tightSpiralTrait", i.tightSpiralTrait);
            sp.ParameterSet.Parameters.AddWithValue("toughRating", i.toughRating);
            sp.ParameterSet.Parameters.AddWithValue("truckRating", i.truckRating);
            sp.ParameterSet.Parameters.AddWithValue("weight", i.weight);
            sp.ParameterSet.Parameters.AddWithValue("yACCatchTrait", i.yACCatchTrait);
            sp.ParameterSet.Parameters.AddWithValue("yearsPro", i.yearsPro);
            sp.ParameterSet.Parameters.AddWithValue("zoneCoverRating", i.zoneCoverRating);

            return StoredProc.NonQuery(sp);
        }

        public void UpdatePlayerAbility(int leagueId, int rosterId, JSONRosters.Signatureslotlist ability)
        {
            var sp = new StoredProc
            {
                Name = "PlayerAbility_update",
                ParameterSet = new SqlCommand()
            };

            sp.ParameterSet.Parameters.AddWithValue("@leagueId", leagueId);
            sp.ParameterSet.Parameters.AddWithValue("@rosterId", rosterId);

            sp.ParameterSet.Parameters.AddWithValue("@signatureLogoId", ability.signatureAbility.signatureLogoId);
            sp.ParameterSet.Parameters.AddWithValue("@isEmpty", ability.isEmpty);
            sp.ParameterSet.Parameters.AddWithValue("@isLocked", ability.locked);
            sp.ParameterSet.Parameters.AddWithValue("@ovrThreshold", ability.ovrThreshold);

            var status = StoredProc.NonQuery(sp);
        }

    }
}
