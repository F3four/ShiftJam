using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ShuffledMusicPlayer : MonoBehaviour
{
    [SerializeField] private List<AudioClip> _tracks = new List<AudioClip>();

    private AudioSource _audioSource;
    private List<int> _playOrder = new List<int>();
    private int _currentIndex;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = false;
    }

    private void Start()
    {
        if (_tracks.Count == 0)
        {
            return;
        }

        BuildShuffledOrder();
        PlayNextTrack();
    }

    private void Update()
    {
        if (_tracks.Count == 0 || _audioSource.isPlaying)
        {
            return;
        }

        PlayNextTrack();
    }

    private void BuildShuffledOrder()
    {
        _playOrder.Clear();

        for (int i = 0; i < _tracks.Count; i++)
        {
            _playOrder.Add(i);
        }

        for (int i = _playOrder.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            (_playOrder[i], _playOrder[swapIndex]) = (_playOrder[swapIndex], _playOrder[i]);
        }

        _currentIndex = 0;
    }

    private void PlayNextTrack()
    {
        if (_currentIndex >= _playOrder.Count)
        {
            BuildShuffledOrder();
        }

        AudioClip nextClip = _tracks[_playOrder[_currentIndex]];
        _currentIndex++;

        if (nextClip == null)
        {
            PlayNextTrack();
            return;
        }

        _audioSource.clip = nextClip;
        _audioSource.Play();
    }
}