using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class GameCycleController : MonoBehaviour
{
    [SerializeField] private InputComponentBase _inputComponent;
    [Space]
    [SerializeField] private CubesController _cubeController;
    [SerializeField] private CubeAimer _cubeAimer;
    [SerializeField] private CubeLauncher _cubeLauncher;
    [SerializeField] private LoseChecker _loseChecker;
    [SerializeField] private ScoreController _scoreController;
    [Space]
    [SerializeField] private LevelData _levelData;
    [Space]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerGroup _effectsGroup;
    [SerializeField] private AudioMixerGroup _musicGroup;

    private List<NumCubeBase> _cubes = new List<NumCubeBase>();
    private Coroutine _gameCycle;

    private void Start()
    {
        SoundsManager.InitPool(_effectsGroup, _musicGroup, _audioMixer);
        SoundsManager.PlayMusic("Music");

        _cubeController.Init(_levelData, _scoreController);

        _inputComponent.onChangeX = _cubeAimer.OnChangeX;
        _inputComponent.onChangePower = _cubeAimer.OnChangePower;
        _inputComponent.onTryLaunch = _cubeAimer.TryLaunch;

        LaunchGameCycle();
    }

    public void LaunchGameCycle()
    {
        if (_gameCycle != null)
            StopCoroutine(_gameCycle);

        _scoreController.ResetScore();
        _cubeController.Clear();
        _gameCycle = StartCoroutine(GameCycle());
    }

    private IEnumerator GameCycle()
    {
        while (true)
        {
            CubeObject cubeObject = _cubeController.SpawnCube();

            yield return StartCoroutine(_cubeAimer.AimRoutine(cubeObject));

            _cubeLauncher.Launch(cubeObject, _cubeAimer.PowerT);

            yield return new WaitForSeconds(1);

            if (_loseChecker.IsLose())
            {
                OnLose();
                yield break;
            }
        }
    }

    private void OnLose()
    {
        LaunchGameCycle();
    }
}
