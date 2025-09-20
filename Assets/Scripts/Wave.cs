using UnityEngine;


[System.Serializable]
public class EnemyGroup
{
    public GameObject enemyPrefab;  // specific enemy type
    public int count;               // how many of this enemy
}


[System.Serializable]
public class Wave {

    public EnemyGroup[] enemyGroups;  // multiple enemy types in one wave
	//rate is use for waiting before spawning same wave next enemy jesay new wave kay liye woh 2 seconds ka wait karta so is liye
	public float rate;

}
