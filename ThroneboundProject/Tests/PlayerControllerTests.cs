using NUnit.Framework;
using UnityEngine;
using Core;

public class PlayerControllerTests
{
  [Test]
  public void Player_Jumps_When_Grounded()
  {
    var player = new GameObject().AddComponent<PlayerController>();
    player.isGrounded = true;
    player.Jump();
    Assert.IsFalse(player.isGrounded);
  }
}