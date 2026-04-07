using System;

public static class EventBus
{
    // Economy
    public static event Action<int> OnGoldChanged;
    public static event Action<int> OnScoreChanged;

    // Round
    public static event Action<int>  OnRoundStarted;   // arg: round number

    // Employees
    public static event Action<EmployeeModel> OnEmployeeHired;
    public static event Action<EmployeeModel> OnEmployeeDied;

    // Orders
    public static event Action<OrderModel, BattleResult> OnOrderCompleted;

    // Facilities
    public static event Action<FacilityType> OnFacilityUpgraded;

    // Game over
    public static event Action<int> OnGameOver;        // arg: final score

    // --- Invokers ---
    public static void RaiseGoldChanged(int gold)                             => OnGoldChanged?.Invoke(gold);
    public static void RaiseScoreChanged(int score)                           => OnScoreChanged?.Invoke(score);
    public static void RaiseRoundStarted(int round)                           => OnRoundStarted?.Invoke(round);
    public static void RaiseEmployeeHired(EmployeeModel e)                    => OnEmployeeHired?.Invoke(e);
    public static void RaiseEmployeeDied(EmployeeModel e)                     => OnEmployeeDied?.Invoke(e);
    public static void RaiseOrderCompleted(OrderModel o, BattleResult r)      => OnOrderCompleted?.Invoke(o, r);
    public static void RaiseFacilityUpgraded(FacilityType t)                  => OnFacilityUpgraded?.Invoke(t);
    public static void RaiseGameOver(int finalScore)                          => OnGameOver?.Invoke(finalScore);
}
