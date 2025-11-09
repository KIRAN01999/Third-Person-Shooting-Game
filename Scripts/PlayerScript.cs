using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    [Header("Player Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    public Slider playerHealthSlider;
    private bool isDead = false;

    [Header("Core Components")]
    public CharacterController _controller;
    public Animator _animator;
    private Vector3 _PlayerVelocity;

    [Header("Player Settings")]
    [SerializeField] private float _PlayerSpeed = 1f;
    [SerializeField] private float _RunSpeed = 1.5f;
    [SerializeField] private float _JumpForce = 2f;
    [SerializeField] private float _Gravity = -10f;
    [SerializeField] private bool _Grounded;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Weapons")]
    [SerializeField] private GameObject weapon1;
    [SerializeField] private GameObject weapon2;

    // State tracking
    private bool isWeaponSwitching = false;
    private int currentWeaponIndex = 1; // 1 = no weapon, 2 = weapon1, 3 = weapon2

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip walkingSound;
    [SerializeField] private AudioClip weapon1WalkSound;    // Weapon 1 walking sound (state 2)
    [SerializeField] private AudioClip weapon2WalkSound;



    private void Start()
    {
        InitializeComponents();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }
        currentHealth = maxHealth;
    }

    private void InitializeComponents()
    {
        // Find components if not assigned
        if (_controller == null) _controller = GetComponent<CharacterController>();
        if (_animator == null) _animator = GetComponent<Animator>();

        // Find weapons if not assigned
        if (weapon1 == null) weapon1 = transform.Find("WeaponHolder/Weapon1")?.gameObject;
        if (weapon2 == null) weapon2 = transform.Find("WeaponHolder/Weapon2")?.gameObject;

        // Safety check and initial state
        if (weapon1 != null && weapon2 != null)
        {
            SetInitialWeaponState();
        }
        else
        {
            Debug.LogError("Weapons not found! Check hierarchy for WeaponHolder/Weapon1 and WeaponHolder/Weapon2");
        }
    }

    private void SetInitialWeaponState()
    {
        try
        {
            // Set initial state (no weapon)
            if (weapon1 != null) weapon1.SetActive(false);
            if (weapon2 != null) weapon2.SetActive(false);
            if (_animator != null) _animator.SetBool("withoutweapon", false);
            currentWeaponIndex = 1;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error in SetInitialWeaponState: {e.Message}");
        }
    }

    private void Update()
    {
        if (isDead) return;

        HandleInput();
        UpdateMovement();
        UpdateGroundCheck();
        if (Input.GetKeyDown(KeyCode.W))
        {
            _audioSource.clip = walkingSound;
            _audioSource.loop = true;  // Make the sound loop while key is held
            _audioSource.Play();
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            _audioSource.Stop();
        }
        HandleWalkingSound();
    }
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        playerHealthSlider.value = currentHealth;
        Debug.Log($"Player hit! Damage: {damage}, Current Health: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void HandleInput()
    {
        // Only handle weapon switching if we're not already switching
        if (!isWeaponSwitching)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(1);
            else if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(2);
            else if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchWeapon(3);
        }
    }

    private void SwitchWeapon(int weaponIndex)
    {
        if (weaponIndex == currentWeaponIndex) return;

        isWeaponSwitching = true;

        try
        {
            switch (weaponIndex)
            {
                case 1: // No weapon
                    if (_animator != null) _animator.SetBool("withoutweapon", false);
                    if (weapon1 != null) weapon1.SetActive(false);
                    if (weapon2 != null) weapon2.SetActive(false);
                    break;

                case 2: // Weapon 1
                    if (weapon1 != null)
                    {
                        if (_animator != null) _animator.SetBool("withoutweapon", true);
                        weapon1.SetActive(true);
                        if (weapon2 != null) weapon2.SetActive(false);
                    }
                    break;

                case 3: // Weapon 2
                    if (weapon2 != null)
                    {
                        if (_animator != null) _animator.SetBool("withoutweapon", true);
                        if (weapon1 != null) weapon1.SetActive(false);
                        weapon2.SetActive(true);
                    }
                    break;
            }

            currentWeaponIndex = weaponIndex;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error switching weapon: {e.Message}");
        }
        finally
        {
            isWeaponSwitching = false;
        }
    }

    private void UpdateMovement()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        if (_animator != null)
        {
            _animator.SetFloat("SpeedX", inputX, 0.07f, Time.deltaTime);
            _animator.SetFloat("SpeedZ", inputZ, 0.07f, Time.deltaTime);
        }

        Vector3 moveDir = transform.forward * inputZ + transform.right * inputX;
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
            ? _RunSpeed
            : _PlayerSpeed;

        if (_controller != null)
        {
            _controller.Move(moveDir * currentSpeed * Time.deltaTime);
        }

        // Handle jumping
        HandleJumping();
    }

    private void HandleJumping()
    {
        bool jumpButton = Input.GetKeyDown(KeyCode.Space);

        if (Physics.Raycast(transform.position + new Vector3(0f, 0.2f, 0f), Vector3.down, 0.35f))
        {
            _Grounded = true;
        }
        else
        {
            _Grounded = false;
        }

        if (_Grounded && _PlayerVelocity.y < 0)
        {
            _PlayerVelocity.y = -2f;
        }

        if (jumpButton && _Grounded)
        {
            _PlayerVelocity.y += Mathf.Sqrt(_JumpForce * -3f * _Gravity);
        }

        _PlayerVelocity.y += _Gravity * Time.deltaTime;

        if (_controller != null)
        {
            _controller.Move(_PlayerVelocity * Time.deltaTime);
        }
    }

    private void UpdateGroundCheck()
    {
        if (groundCheck != null)
        {
            _Grounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
    }
    private void HandleWalkingSound()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            // Choose the correct audio clip based on current weapon state
            switch (currentWeaponIndex)
            {
                case 1: // No weapon (normal state)
                    _audioSource.clip = walkingSound;
                    break;
                case 2: // Weapon 1
                    _audioSource.clip = weapon1WalkSound;
                    break;
                case 3: // Weapon 2
                    _audioSource.clip = weapon2WalkSound;
                    break;
            }

            _audioSource.loop = true;
            _audioSource.Play();
        }

        if (Input.GetKeyUp(KeyCode.W))
        {
            _audioSource.Stop();
        }
    }
    private void Die()
    {
        isDead = true;
        Debug.Log("Player died!");

        // Disable controller
        if (_controller != null)
        {
            _controller.enabled = false;
        }

        // Play death animation
        if (_animator != null)
        {
            _animator.SetBool("isDead", true);
            // Reset other animation parameters
            _animator.SetFloat("SpeedX", 0);
            _animator.SetFloat("SpeedZ", 0);
        }

        // Stop all sounds
        if (_audioSource != null)
        {
            _audioSource.Stop();
        }

        // Disable weapons
        if (weapon1 != null) weapon1.SetActive(false);
        if (weapon2 != null) weapon2.SetActive(false);
    }

}