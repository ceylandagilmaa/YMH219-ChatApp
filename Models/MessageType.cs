namespace ChatApp.Models;

/// <summary>
/// İstemci ile sunucu arasında iletilen mesaj paketinin türü.
/// </summary>
public enum MessageType
{
    /// <summary>
    /// Odadaki herkese giden genel sohbet mesajı.
    /// </summary>
    Chat,

    /// <summary>
    /// Yeni bir kullanıcının sunucuya katıldığını bildiren paket.
    /// </summary>
    Join,

    /// <summary>
    /// Bir kullanıcının sunucudan ayrıldığını bildiren paket.
    /// </summary>
    Leave,

    /// <summary>
    /// Belirli bir kullanıcıya giden özel (birebir) fısıldama mesajı.
    /// </summary>
    Private,

    /// <summary>
    /// Sunucunun istemcilere güncel aktif kullanıcı listesini gönderdiği paket.
    /// </summary>
    UserList,

    /// <summary>
    /// Sistem veya sunucu durum bilgilendirme mesajı.
    /// </summary>
    System
}
